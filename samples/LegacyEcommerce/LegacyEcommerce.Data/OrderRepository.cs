using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LegacyEcommerce.Models;
using LegacyEcommerce.Utilities;

namespace LegacyEcommerce.Data
{
    public class OrderRepository : IOrderRepository
    {
        public int CreateOrder(int userId, List<CartItem> cartItems, string shippingAddress)
        {
            // LEGACY PATTERN: Business logic for total calculation lives in the data layer.
            decimal totalAmount = 0;

            foreach (var cartItem in cartItems)
            {
                totalAmount += cartItem.UnitPrice * cartItem.Quantity;
            }

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int orderId;

                        using (var command = new SqlCommand("sp_CreateOrder", connection, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@UserId", userId);
                            command.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            command.Parameters.AddWithValue("@ShippingAddress", shippingAddress);

                            var orderIdParameter = new SqlParameter("@OrderId", SqlDbType.Int);
                            orderIdParameter.Direction = ParameterDirection.Output;
                            command.Parameters.Add(orderIdParameter);

                            command.ExecuteNonQuery();
                            orderId = Convert.ToInt32(orderIdParameter.Value);
                        }

                        foreach (var cartItem in cartItems)
                        {
                            using (var insertCommand = new SqlCommand(
                                "INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice)",
                                connection,
                                transaction))
                            {
                                insertCommand.Parameters.AddWithValue("@OrderId", orderId);
                                insertCommand.Parameters.AddWithValue("@ProductId", cartItem.ProductId);
                                insertCommand.Parameters.AddWithValue("@Quantity", cartItem.Quantity);
                                insertCommand.Parameters.AddWithValue("@UnitPrice", cartItem.UnitPrice);
                                insertCommand.ExecuteNonQuery();
                            }

                            using (var updateCommand = new SqlCommand(
                                "UPDATE Products SET StockQuantity = StockQuantity - @Quantity WHERE ProductId = @ProductId",
                                connection,
                                transaction))
                            {
                                updateCommand.Parameters.AddWithValue("@Quantity", cartItem.Quantity);
                                updateCommand.Parameters.AddWithValue("@ProductId", cartItem.ProductId);
                                updateCommand.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();

                        // LEGACY PATTERN: Email sending happens from the data layer.
                        EmailHelper.SendEmail(
                            "operations@legacyecommerce.local",
                            "Order Created",
                            "Order #" + orderId + " was created for user " + userId + ".");

                        return orderId;
                    }
                    catch
                    {
                        // LEGACY PATTERN: Manual transaction handling with rollback in repository code.
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<Order> GetOrdersByUser(int userId)
        {
            var dataTable = DatabaseHelper.ExecuteStoredProcedure(
                "sp_GetOrdersByUser",
                new SqlParameter("@UserId", userId));

            var orders = new List<Order>();

            foreach (DataRow row in dataTable.Rows)
            {
                var order = new Order();
                order.OrderId = row["OrderId"] == DBNull.Value ? 0 : Convert.ToInt32(row["OrderId"]);
                order.UserId = row["UserId"] == DBNull.Value ? 0 : Convert.ToInt32(row["UserId"]);
                order.TotalAmount = row["TotalAmount"] == DBNull.Value ? 0M : Convert.ToDecimal(row["TotalAmount"]);
                order.ShippingAddress = row["ShippingAddress"] == DBNull.Value ? string.Empty : row["ShippingAddress"].ToString();
                order.OrderDate = row["OrderDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["OrderDate"]);
                order.Status = row["Status"] == DBNull.Value ? string.Empty : row["Status"].ToString();
                order.ItemCount = row.Table.Columns.Contains("ItemCount") && row["ItemCount"] != DBNull.Value ? Convert.ToInt32(row["ItemCount"]) : 0;
                orders.Add(order);
            }

            return orders;
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            var dataTable = DatabaseHelper.ExecuteStoredProcedureWithParams(
                "SELECT oi.OrderItemId, oi.OrderId, oi.ProductId, p.Name AS ProductName, oi.Quantity, oi.UnitPrice " +
                "FROM OrderItems oi INNER JOIN Products p ON oi.ProductId = p.ProductId WHERE oi.OrderId = @OrderId",
                new SqlParameter("@OrderId", orderId));
            var orderItems = new List<OrderItem>();

            foreach (DataRow row in dataTable.Rows)
            {
                var orderItem = new OrderItem();
                orderItem.OrderItemId = row["OrderItemId"] == DBNull.Value ? 0 : Convert.ToInt32(row["OrderItemId"]);
                orderItem.OrderId = row["OrderId"] == DBNull.Value ? 0 : Convert.ToInt32(row["OrderId"]);
                orderItem.ProductId = row["ProductId"] == DBNull.Value ? 0 : Convert.ToInt32(row["ProductId"]);
                orderItem.ProductName = row["ProductName"] == DBNull.Value ? string.Empty : row["ProductName"].ToString();
                orderItem.Quantity = row["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(row["Quantity"]);
                orderItem.UnitPrice = row["UnitPrice"] == DBNull.Value ? 0M : Convert.ToDecimal(row["UnitPrice"]);
                orderItems.Add(orderItem);
            }

            return orderItems;
        }
    }
}
