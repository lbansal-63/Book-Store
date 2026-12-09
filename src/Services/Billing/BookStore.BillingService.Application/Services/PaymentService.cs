using BookStore.BillingService.Application.Common;
using BookStore.BillingService.Application.DTOs;
using BookStore.BillingService.Application.Interfaces;
using BookStore.BillingService.Domain.Entities;
using BookStore.BillingService.Domain.Enums;
using BookStore.BillingService.Domain.Interfaces;

namespace BookStore.BillingService.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(IOrderRepository orderRepository, IPaymentRepository paymentRepository)
    {
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
    }

    public async Task<ServiceResult<PaymentResponseDto>> ProcessPaymentAsync(int userId, ProcessPaymentRequestDto request)
    {
        var order = await _orderRepository.GetByIdWithDetailsAsync(request.OrderId);
        if (order is null || order.UserId != userId)
        {
            return ServiceResult<PaymentResponseDto>.NotFound("Order not found.");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            return ServiceResult<PaymentResponseDto>.BadRequest("Cannot process payment for a cancelled order.");
        }

        if (order.Payment is not null && order.Payment.Status == PaymentStatus.Success)
        {
            return ServiceResult<PaymentResponseDto>.BadRequest("Payment has already been completed for this order.");
        }

        var now = DateTime.UtcNow;
        var method = request.PaymentMethod ?? order.Payment?.PaymentMethod ?? PaymentMethod.Card;
        var status = request.SimulateSuccess ? PaymentStatus.Success : PaymentStatus.Failed;
        var transactionId = $"TXN-{Guid.NewGuid():N}"[..16].ToUpperInvariant();

        if (order.Payment is null)
        {
            var payment = new Payment
            {
                OrderId = order.OrderId,
                UserId = userId,
                Amount = order.TotalAmount,
                PaymentMethod = method,
                TransactionId = transactionId,
                Status = status,
                PaidAt = request.SimulateSuccess ? now : null
            };

            await _paymentRepository.AddAsync(payment);
            order.Payment = payment;
        }
        else
        {
            order.Payment.PaymentMethod = method;
            order.Payment.TransactionId = transactionId;
            order.Payment.Status = status;
            order.Payment.PaidAt = request.SimulateSuccess ? now : null;
            await _paymentRepository.UpdateAsync(order.Payment);
        }

        if (request.SimulateSuccess && order.Status == OrderStatus.Pending)
        {
            order.Status = OrderStatus.Confirmed;
            order.UpdatedAt = now;
            await _orderRepository.UpdateAsync(order);
        }

        var message = request.SimulateSuccess ? "Payment processed successfully." : "Payment failed.";
        return request.SimulateSuccess
            ? ServiceResult<PaymentResponseDto>.Ok(order.Payment.ToDto(), message)
            : ServiceResult<PaymentResponseDto>.BadRequest(message);
    }

    public async Task<ServiceResult<PaymentResponseDto>> GetPaymentByOrderIdAsync(int userId, int orderId)
    {
        var payment = await _paymentRepository.GetByOrderIdAsync(orderId);
        if (payment is null || payment.UserId != userId)
        {
            return ServiceResult<PaymentResponseDto>.NotFound("Payment not found for this order.");
        }

        return ServiceResult<PaymentResponseDto>.Ok(payment.ToDto());
    }
}
