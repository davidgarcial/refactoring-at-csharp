using System;
using System.Collections.Generic;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// AFTER: Replace Method with Method Object
    /// The complex method has been transformed into a dedicated class
    /// Local variables become fields, allowing us to split the logic into multiple methods
    /// </summary>
    public class MortgageCalculatorAfter
    {
        // Simple entry point that delegates to the Method Object
        public MortgageResult CalculateMortgage(
            decimal principal,
            decimal annualInterestRate,
            int termInYears,
            decimal propertyTax,
            decimal homeInsurance,
            decimal pmi,
            decimal hoaFees)
        {
            var calculator = new MortgageCalculation(
                principal,
                annualInterestRate,
                termInYears,
                propertyTax,
                homeInsurance,
                pmi,
                hoaFees);

            return calculator.Calculate();
        }
    }

    /// <summary>
    /// Method Object: Transforms local variables into fields
    /// This allows us to split the complex calculation into multiple small methods
    /// Each method can access the fields without needing parameters
    /// </summary>
    public class MortgageCalculation
    {
        // Input parameters as fields
        private readonly decimal _principal;
        private readonly decimal _annualInterestRate;
        private readonly int _termInYears;
        private readonly decimal _propertyTax;
        private readonly decimal _homeInsurance;
        private readonly decimal _pmi;
        private readonly decimal _hoaFees;

        // Calculated values as fields (formerly local variables)
        private int _numberOfPayments;
        private decimal _monthlyInterestRate;
        private decimal _monthlyPrincipalAndInterest;
        private decimal _monthlyPropertyTax;
        private decimal _monthlyInsurance;
        private decimal _monthlyPmi;
        private decimal _monthlyHoa;
        private decimal _totalMonthlyPayment;

        // Accumulator fields
        private decimal _totalInterestPaid;
        private decimal _totalPrincipalPaid;
        private List<PaymentDetail> _schedule;

        public MortgageCalculation(
            decimal principal,
            decimal annualInterestRate,
            int termInYears,
            decimal propertyTax,
            decimal homeInsurance,
            decimal pmi,
            decimal hoaFees)
        {
            _principal = principal;
            _annualInterestRate = annualInterestRate;
            _termInYears = termInYears;
            _propertyTax = propertyTax;
            _homeInsurance = homeInsurance;
            _pmi = pmi;
            _hoaFees = hoaFees;
        }

        // Main calculation method - now reads like a clear workflow
        public MortgageResult Calculate()
        {
            InitializeCalculationParameters();
            CalculateMonthlyPayments();
            BuildAmortizationSchedule();

            return BuildResult();
        }

        private void InitializeCalculationParameters()
        {
            _numberOfPayments = _termInYears * 12;
            _monthlyInterestRate = _annualInterestRate / 12 / 100;
        }

        private void CalculateMonthlyPayments()
        {
            _monthlyPrincipalAndInterest = CalculatePrincipalAndInterest();
            _monthlyPropertyTax = _propertyTax / 12;
            _monthlyInsurance = _homeInsurance / 12;
            _monthlyPmi = _pmi / 12;
            _monthlyHoa = _hoaFees / 12;

            _totalMonthlyPayment = _monthlyPrincipalAndInterest +
                                  _monthlyPropertyTax +
                                  _monthlyInsurance +
                                  _monthlyPmi +
                                  _monthlyHoa;
        }

        private decimal CalculatePrincipalAndInterest()
        {
            if (_monthlyInterestRate == 0)
            {
                return _principal / _numberOfPayments;
            }

            decimal numerator = _monthlyInterestRate *
                               (decimal)Math.Pow((double)(1 + _monthlyInterestRate), _numberOfPayments);
            decimal denominator = (decimal)Math.Pow((double)(1 + _monthlyInterestRate), _numberOfPayments) - 1;

            return _principal * (numerator / denominator);
        }

        private void BuildAmortizationSchedule()
        {
            _schedule = new List<PaymentDetail>();
            _totalInterestPaid = 0;
            _totalPrincipalPaid = 0;

            decimal remainingBalance = _principal;

            for (int month = 1; month <= _numberOfPayments; month++)
            {
                var payment = CreatePaymentDetail(month, ref remainingBalance);
                _schedule.Add(payment);
            }
        }

        private PaymentDetail CreatePaymentDetail(int month, ref decimal remainingBalance)
        {
            decimal interestPayment = CalculateInterestPayment(remainingBalance);
            decimal principalPayment = CalculatePrincipalPayment(interestPayment);

            UpdateAccumulators(principalPayment, interestPayment, ref remainingBalance);

            return new PaymentDetail
            {
                Month = month,
                PrincipalPayment = principalPayment,
                InterestPayment = interestPayment,
                PropertyTax = _monthlyPropertyTax,
                Insurance = _monthlyInsurance,
                PMI = _monthlyPmi,
                HOA = _monthlyHoa,
                TotalPayment = CalculateTotalPayment(principalPayment, interestPayment),
                RemainingBalance = Math.Max(0, remainingBalance)
            };
        }

        private decimal CalculateInterestPayment(decimal remainingBalance)
        {
            return remainingBalance * _monthlyInterestRate;
        }

        private decimal CalculatePrincipalPayment(decimal interestPayment)
        {
            return _monthlyPrincipalAndInterest - interestPayment;
        }

        private void UpdateAccumulators(decimal principalPayment, decimal interestPayment, ref decimal remainingBalance)
        {
            remainingBalance -= principalPayment;
            _totalInterestPaid += interestPayment;
            _totalPrincipalPaid += principalPayment;
        }

        private decimal CalculateTotalPayment(decimal principalPayment, decimal interestPayment)
        {
            return principalPayment + interestPayment +
                   _monthlyPropertyTax + _monthlyInsurance +
                   _monthlyPmi + _monthlyHoa;
        }

        private MortgageResult BuildResult()
        {
            return new MortgageResult
            {
                MonthlyPayment = _totalMonthlyPayment,
                TotalInterestPaid = _totalInterestPaid,
                TotalPrincipalPaid = _totalPrincipalPaid,
                TotalTaxPaid = _monthlyPropertyTax * _numberOfPayments,
                TotalInsurancePaid = _monthlyInsurance * _numberOfPayments,
                TotalPmiPaid = _monthlyPmi * _numberOfPayments,
                TotalHoaPaid = _monthlyHoa * _numberOfPayments,
                TotalPaid = _totalMonthlyPayment * _numberOfPayments,
                Schedule = _schedule
            };
        }
    }
}
