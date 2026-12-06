Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Friend Module KioskDatabase
    Friend Const PayAtCounter As String = "Pay at Counter"
    Private sessionConnection As String
    Friend Enum OrderQueueView
        Active
        History
    End Enum

    Friend NotInheritable Class ProductRecord
        Public Property Id As Long
        Public Property Name As String
        Public Property Category As String
        Public Property Description As String
        Public Property Price As Decimal
        Public Property Stock As Integer
        Public Property Photo As Byte()
    End Class

    Friend NotInheritable Class OrderLine
        Public Property ProductId As Long
        Public Property ProductName As String
        Public Property UnitPrice As Decimal
        Public Property Quantity As Integer
    End Class

    Friend NotInheritable Class OrderRecord
        Public Property Id As Long
        Public Property PlacedAt As Date
        Public Property CompletedAt As Date?
        Public Property Status As String
        Public Property PaymentMethod As String
        Public Property PaymentStatus As String
        Public Property DiningOption As String
        Public Property Total As Decimal
        Public ReadOnly Property Items As New List(Of OrderLine)()
        Public ReadOnly Property OrderNumber As String
            Get
                Return $"ORD-{Id:0000}"
            End Get
        End Property
    End Class

    Friend NotInheritable Class OrderUnavailableException
        Inherits InvalidOperationException

        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class

    Friend Function ConnectAtStartup(owner As Form) As Boolean
        If sessionConnection IsNot Nothing Then Return True
        Using dialog As New Form With {.Text = "Connect to MySQL", .Width = 350, .Height = 255,
                .StartPosition = FormStartPosition.CenterParent, .FormBorderStyle = FormBorderStyle.FixedDialog,
                .MinimizeBox = False, .MaximizeBox = False}
            Dim labels = {"Server", "Port", "Username", "Password"}
            Dim defaults = {"localhost", "3306", "", ""}
            Dim fields(3) As TextBox
            For i As Integer = 0 To 3
                dialog.Controls.Add(New Label With {.Text = labels(i), .Left = 12, .Top = 20 + 36 * i})
                fields(i) = New TextBox With {.Text = defaults(i), .Left = 115, .Top = 16 + 36 * i, .Width = 190}
                dialog.Controls.Add(fields(i))
            Next
            fields(3).UseSystemPasswordChar = True
            Dim connect As New Button With {.Text = "Connect", .Left = 215, .Top = 166, .Width = 90,
                .DialogResult = DialogResult.OK}
            dialog.Controls.Add(connect)
            dialog.AcceptButton = connect
            While dialog.ShowDialog(owner) = DialogResult.OK
                Try
                    Dim settings As New MySqlConnectionStringBuilder With {
                        .Server = fields(0).Text.Trim(), .Port = UInteger.Parse(fields(1).Text),
                        .UserID = fields(2).Text.Trim(), .Password = fields(3).Text,
                        .Database = "phantom_kiosk", .AllowUserVariables = True}
                    Using connection As New MySqlConnection(settings.ConnectionString)
                        Try
                            connection.Open()
                        Catch ex As MySqlException When ex.Number = 1049
                            Dim serverSettings As New MySqlConnectionStringBuilder(settings.ConnectionString)
                            serverSettings.Database = ""
                            Using server As New MySqlConnection(serverSettings.ConnectionString)
                                server.Open()
                                RunSetup(server)
                            End Using
                            connection.Open()
                        End Try
                        Dim version As Object
                        Try
                            Using check As New MySqlCommand("SELECT version_no FROM kiosk_setup WHERE version_no=1", connection)
                                version = check.ExecuteScalar()
                            End Using
                        Catch ex As MySqlException When ex.Number = 1146
                            version = Nothing
                        End Try
                        If version Is Nothing Then RunSetup(connection)
                    End Using
                    sessionConnection = settings.ConnectionString
                    Return True
                Catch ex As Exception
                    ShowDatabaseError(owner, "Check your MySQL login and that the server is running. If setup permission is denied, ask the database administrator to import phantom_kiosk.sql.", ex)
                End Try
            End While
        End Using
        Return False
    End Function

    Private Sub RunSetup(connection As MySqlConnection)
        Dim asm = GetType(ProductRecord).Assembly
        Dim resource = asm.GetManifestResourceNames().SingleOrDefault(Function(n) n.EndsWith("phantom_kiosk.sql", StringComparison.OrdinalIgnoreCase))
        If resource Is Nothing Then Throw New IOException("Set phantom_kiosk.sql to Embedded Resource in the VB project.")
        Using reader As New StreamReader(asm.GetManifestResourceStream(resource))
            For Each statement In reader.ReadToEnd().Split(";"c)
                If String.IsNullOrWhiteSpace(statement) Then Continue For
                ' An existing database only needs table and starter-menu setup.
                If connection.Database = "phantom_kiosk" AndAlso statement.TrimStart().StartsWith("CREATE DATABASE") Then Continue For
                Using command As New MySqlCommand(statement, connection)
                    command.ExecuteNonQuery()
                End Using
            Next
        End Using
    End Sub

    Private Function OpenDatabase() As MySqlConnection
        If sessionConnection Is Nothing Then Throw New InvalidOperationException("Open the dashboard and connect to MySQL first.")
        Dim connection As New MySqlConnection(sessionConnection)
        Try
            connection.Open()
            Return connection
        Catch
            connection.Dispose()
            Throw
        End Try
    End Function

    Private Function Sql(connection As MySqlConnection, tx As MySqlTransaction, query As String, ParamArray values As Object()) As MySqlCommand
        Dim command As New MySqlCommand(query, connection, tx)
        For i As Integer = 0 To values.Length - 1
            command.Parameters.AddWithValue("@p" & i.ToString(), If(values(i), DBNull.Value))
        Next
        Return command
    End Function

    Friend Sub ShowDatabaseError(owner As Form, message As String, ex As Exception)
        MessageBox.Show(owner, message & Environment.NewLine & ex.Message, "Phantom Kiosk", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Friend Function CalculateTax(subtotal As Decimal) As Decimal
        Return Math.Round(subtotal * 0.12D, 2, MidpointRounding.AwayFromZero)
    End Function

    Friend Function GetProducts(Optional category As String = "") As List(Of ProductRecord)
        Dim products As New List(Of ProductRecord)
        Using db = OpenDatabase(), cmd = Sql(db, Nothing,
                "SELECT id,name,category,description,price,stock,photo FROM products WHERE active=1 AND (@p0='' OR category=@p0) ORDER BY id", category),
                r = cmd.ExecuteReader()
            While r.Read()
                products.Add(New ProductRecord With {.Id = r.GetInt64(0), .Name = r.GetString(1), .Category = r.GetString(2),
                    .Description = r.GetString(3), .Price = r.GetDecimal(4), .Stock = r.GetInt32(5),
                    .Photo = If(r.IsDBNull(6), Nothing, DirectCast(r.GetValue(6), Byte()))})
            End While
        End Using
        Return products
    End Function

    Friend Sub SaveProduct(product As ProductRecord, expectedStock As Integer)
        Using db = OpenDatabase()
            If product.Id = 0 Then
                Using cmd = Sql(db, Nothing, "INSERT INTO products(name,category,price,stock,photo) VALUES(@p0,@p1,@p2,@p3,@p4)",
                        product.Name, product.Category, product.Price, product.Stock, product.Photo)
                    cmd.ExecuteNonQuery()
                End Using
            Else
                Using cmd = Sql(db, Nothing, "UPDATE products SET name=@p0,category=@p1,price=@p2,stock=@p3,photo=@p4 WHERE id=@p5 AND stock=@p6 AND active=1",
                        product.Name, product.Category, product.Price, product.Stock, product.Photo, product.Id, expectedStock)
                    If cmd.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException("Stock changed. Reload the inventory before saving.")
                End Using
            End If
        End Using
    End Sub

    Friend Sub RemoveProduct(id As Long)
        Using db = OpenDatabase(), cmd = Sql(db, Nothing, "UPDATE products SET active=0 WHERE id=@p0", id)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Friend Function PlaceOrder(items As List(Of OrderLine), paymentMethod As String, diningOption As String) As String
        If items.Count = 0 Then Throw New OrderUnavailableException("Your cart is empty.")
        Dim subtotal = items.Sum(Function(line) line.UnitPrice * line.Quantity)
        Using db = OpenDatabase(), tx = db.BeginTransaction()
            Dim orderId As Long
            Using cmd = Sql(db, tx, "INSERT INTO orders(payment_method,dining_option,total) VALUES(@p0,@p1,@p2)",
                    paymentMethod, diningOption, subtotal + CalculateTax(subtotal))
                cmd.ExecuteNonQuery()
                orderId = cmd.LastInsertedId
            End Using
            For Each line In items.OrderBy(Function(entry) entry.ProductId)
                If line.Quantity < 1 Then Throw New OrderUnavailableException("Invalid quantity.")
                Using cmd = Sql(db, tx, "UPDATE products SET stock=stock-@p0 WHERE id=@p1 AND stock>=@p0 AND price=@p2 AND active=1",
                        line.Quantity, line.ProductId, line.UnitPrice)
                    If cmd.ExecuteNonQuery() <> 1 Then Throw New OrderUnavailableException(line.ProductName & " has changed or has insufficient stock.")
                End Using
                Using cmd = Sql(db, tx, "INSERT INTO order_items(order_id,product_id,product_name,unit_price,quantity) VALUES(@p0,@p1,@p2,@p3,@p4)",
                        orderId, line.ProductId, line.ProductName, line.UnitPrice, line.Quantity)
                    cmd.ExecuteNonQuery()
                End Using
            Next
            tx.Commit()
            Return $"ORD-{orderId:0000}"
        End Using
    End Function

    Friend Function GetOrders(Optional completedOnly As Boolean = False, Optional queueView As OrderQueueView = OrderQueueView.Active) As List(Of OrderRecord)
        Dim filter As String
        If completedOnly Then
            filter = "o.status='Completed'"
        ElseIf queueView = OrderQueueView.History Then
            filter = "o.status IN ('Completed','Cancelled') AND o.archived=0"
        Else
            filter = "o.status IN ('New','Preparing','Ready')"
        End If
        Dim query = "SELECT o.id,o.placed_at,o.completed_at,o.status,o.payment_method,o.payment_status,o.dining_option,o.total,
                     i.product_id,i.product_name,i.unit_price,i.quantity FROM orders o LEFT JOIN order_items i ON i.order_id=o.id
                     WHERE " & filter & " ORDER BY o.id DESC,i.id"
        Dim orders As New List(Of OrderRecord)
        Dim current As OrderRecord = Nothing
        Using db = OpenDatabase(), cmd = Sql(db, Nothing, query), r = cmd.ExecuteReader()
            While r.Read()
                If current Is Nothing OrElse current.Id <> r.GetInt64(0) Then
                    current = New OrderRecord With {.Id = r.GetInt64(0), .PlacedAt = r.GetDateTime(1), .Status = r.GetString(3),
                        .PaymentMethod = r.GetString(4), .PaymentStatus = r.GetString(5), .DiningOption = r.GetString(6), .Total = r.GetDecimal(7)}
                    If Not r.IsDBNull(2) Then current.CompletedAt = r.GetDateTime(2)
                    orders.Add(current)
                End If
                If Not r.IsDBNull(8) Then current.Items.Add(New OrderLine With {.ProductId = r.GetInt64(8), .ProductName = r.GetString(9),
                    .UnitPrice = r.GetDecimal(10), .Quantity = r.GetInt32(11)})
            End While
        End Using
        Return orders
    End Function

    Friend Function MarkOrderPaid(id As Long) As Boolean
        Using db = OpenDatabase(), cmd = Sql(db, Nothing, "UPDATE orders SET payment_status='Paid' WHERE id=@p0 AND status='New' AND payment_status='Unpaid'", id)
            Return cmd.ExecuteNonQuery() = 1
        End Using
    End Function

    Friend Function UpdateOrderStatus(id As Long, oldStatus As String, newStatus As String) As Boolean
        If Not ((oldStatus = "New" AndAlso newStatus = "Preparing") OrElse
                (oldStatus = "Preparing" AndAlso newStatus = "Ready") OrElse
                (oldStatus = "Ready" AndAlso newStatus = "Completed")) Then Return False
        Using db = OpenDatabase(), cmd = Sql(db, Nothing, "UPDATE orders SET status=@p0,completed_at=IF(@p0='Completed',NOW(),NULL) WHERE id=@p1 AND status=@p2 AND payment_status='Paid'", newStatus, id, oldStatus)
            Return cmd.ExecuteNonQuery() = 1
        End Using
    End Function

    Friend Function CancelUnpaidOrder(id As Long) As Boolean
        Using db = OpenDatabase(), tx = db.BeginTransaction()
            Using cmd = Sql(db, tx, "UPDATE orders SET status='Cancelled' WHERE id=@p0 AND status='New' AND payment_status='Unpaid'", id)
                If cmd.ExecuteNonQuery() <> 1 Then Return False
            End Using
            Using cmd = Sql(db, tx, "UPDATE products p JOIN (SELECT product_id,SUM(quantity) AS qty FROM order_items WHERE order_id=@p0 GROUP BY product_id) i ON i.product_id=p.id SET p.stock=p.stock+i.qty", id)
                cmd.ExecuteNonQuery()
            End Using
            tx.Commit()
            Return True
        End Using
    End Function

    Friend Sub ArchiveCompletedOrders()
        Using db = OpenDatabase(), cmd = Sql(db, Nothing, "UPDATE orders SET archived=1 WHERE status='Completed' AND archived=0")
            cmd.ExecuteNonQuery()
        End Using
    End Sub
End Module
