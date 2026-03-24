using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Common;
using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Entities
{
    public enum MovementType
    {
        Receive = 1,
        Ship = 2,
        Adjust = 3,
        Transfer = 4
    }
    public sealed class Movement : BaseEntity
    {
        public MovementType Type { get; private set; }
        public int ProductId { get; private set; }
        public int? FromWarehouseId { get; private set; }
        public int? ToWarehouseId { get; private set; }

        public Quantity Quantity { get; private set; }

        public string? Reason { get; private set; }
        public string? Reference { get; private set; }

        public string PerformedBy { get; private set; }
        public DateTime PerformedAt { get; private set; }

        private Movement() { }

        private Movement(
            MovementType type,
            int productId,
            Quantity quantity,
            string performedBy,
            int? fromWarehouseId = null,
            int? toWarehouseId = null,
            string? reason = null,
            string? reference = null)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid ProductId.");
            if (string.IsNullOrWhiteSpace(performedBy))
                throw new ArgumentException("PerformedBy is required.");
            Type = type;
            ProductId = productId;
            Quantity = quantity;
            FromWarehouseId = fromWarehouseId;
            ToWarehouseId = toWarehouseId;
            Reason = reason?.Trim();
            Reference = reference?.Trim();
            PerformedBy = performedBy.Trim();
            PerformedAt = DateTime.UtcNow;
        }

        public static Movement CreateReceive(int productId,
            int warehouseId, Quantity quantity,
            string performedBy, string? reason = null,
            string? reference = null)
            => new Movement(MovementType.Receive,
                productId, quantity, performedBy,
                toWarehouseId: warehouseId, reason: reason, reference: reference);

        public static Movement CreateShip(int productId, int warehouseId, Quantity quantity, string performedBy, string? reason = null, string? reference = null)
            => new Movement(MovementType.Ship, productId, quantity, performedBy, fromWarehouseId: warehouseId, reason: reason, reference: reference);

        public static Movement CreateAdjust(int productId, int warehouseId, Quantity quantity, string performedBy, string? reason = null, string? reference = null)
            => new Movement(MovementType.Adjust, productId, quantity, performedBy, fromWarehouseId: warehouseId, toWarehouseId: warehouseId, reason: reason, reference: reference);

        public static Movement CreateTransfer(int productId, int fromWarehouseId, int toWarehouseId, Quantity quantity, string performedBy, string? reason = null, string? reference = null)
            => new Movement(MovementType.Transfer, productId, quantity, performedBy, fromWarehouseId, toWarehouseId, reason, reference);
    }
}

