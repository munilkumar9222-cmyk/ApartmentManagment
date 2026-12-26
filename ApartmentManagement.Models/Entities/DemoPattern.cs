using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static ApartmentManagement.Models.Entities.DemoPattern;

namespace ApartmentManagement.Models.Entities
{
    public class DemoPattern
    {

        public interface IPay
        {
            void Pay(int Amount);

        }
        public interface IRefund
        {
            void Refund(int Amount);
        }

        public class RozarPay : IPay
        {

            public void Pay(int Amount)
            {


            }
        }
        public class RozarRefund : IRefund
        {
            public void Refund(int Amount)
            {


            }

        }


        public class PayPalPay : IPay
        {

            public void Pay(int Amount)
            {


            }
        }
        public class PayPalRefund : IRefund
        {
            public void Refund(int Amount)
            {


            }

        }


        public interface IPaymentFactory
        {
            IPay CretePayment();
            IRefund refundPayment();
        }


        public class RozarPayFactory : IPaymentFactory
        {

            public IPay CretePayment()
            {
                return new RozarPay();


            }


            public IRefund refundPayment()
            {
                return new RozarRefund();

            }

        }


        public class PayPalFactory : IPaymentFactory
        {

            public IPay CretePayment()
            {
                return new PayPalPay();


            }


            public IRefund refundPayment()
            {
                return new PayPalRefund();

            }
        }



        public void payment(int amount)
        {
            IPaymentFactory factory = new RozarPayFactory();

            IPay payment = factory.CretePayment();
            IRefund refund = factory.refundPayment();

            payment.Pay(20000);
            refund.Refund(5000);

        }



    }
}
