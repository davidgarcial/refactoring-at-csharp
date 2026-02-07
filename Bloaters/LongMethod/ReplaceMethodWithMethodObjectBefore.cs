using System;
using System.Collections.Generic;
using System.Linq;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// BEFORE: Replace Method with Method Object
    /// This is a complex method with many local variables and interdependencies
    /// that make it nearly impossible to extract using simple techniques
    /// </summary>
    public class MortgageCalculatorBefore
    {
        public MortgageResult CalculateMortgage(
            decimal principal,
            decimal annualInterestRate,
            int termInYears,
            decimal propertyTax,
            decimal homeInsurance,
            decimal pmi,
            decimal hoaFees)
        {
            // Many local variables with complex interdependencies
            int numberOfPayments = termInYears * 12;
            decimal monthlyInterestRate = annualInterestRate / 12 / 100;

            // Complex calculation that uses previous variables
            decimal monthlyPrincipalAndInterest;
            if (monthlyInterestRate == 0)
            {
                monthlyPrincipalAndInterest = principal / numberOfPayments;
            }
            else
            {
                decimal numerator = monthlyInterestRate * Math.Pow((double)(1 + monthlyInterestRate), numberOfPayments);
                decimal denominator = Math.Pow((double)(1 + monthlyInterestRate), numberOfPayments) - 1;
                monthlyPrincipalAndInterest = principal * (decimal)(numerator / denominator);
            }

            // More calculations building on previous ones
            decimal monthlyPropertyTax = propertyTax / 12;
            decimal monthlyInsurance = homeInsurance / 12;
            decimal monthlyPmi = pmi / 12;
            decimal monthlyHoa = hoaFees / 12;

            decimal totalMonthlyPayment = monthlyPrincipalAndInterest +
                                         monthlyPropertyTax +
                                         monthlyInsurance +
                                         monthlyPmi +
                                         monthlyHoa;

            // Build amortization schedule - more complex logic using all the variables
            var schedule = new List<PaymentDetail>();
            decimal remainingBalance = principal;
            decimal totalInterestPaid = 0;
            decimal totalPrincipalPaid = 0;

            for (int month = 1; month <= numberOfPayments; month++)
            {
                decimal interestPayment = remainingBalance * monthlyInterestRate;
                decimal principalPayment = monthlyPrincipalAndInterest - interestPayment;
                remainingBalance -= principalPayment;
                totalInterestPaid += interestPayment;
                totalPrincipalPaid += principalPayment;

                decimal monthlyTotal = principalPayment + interestPayment +
                                      monthlyPropertyTax + monthlyInsurance +
                                      monthlyPmi + monthlyHoa;

                schedule.Add(new PaymentDetail
                {
                    Month = month,
                    PrincipalPayment = principalPayment,
                    InterestPayment = interestPayment,
                    PropertyTax = monthlyPropertyTax,
                    Insurance = monthlyInsurance,
                    PMI = monthlyPmi,
                    HOA = monthlyHoa,
                    TotalPayment = monthlyTotal,
                    RemainingBalance = Math.Max(0, remainingBalance)
                });
            }

            // Calculate summary statistics
            decimal totalPaid = totalMonthlyPayment * numberOfPayments;
            decimal totalTaxPaid = monthlyPropertyTax * numberOfPayments;
            decimal totalInsurancePaid = monthlyInsurance * numberOfPayments;
            decimal totalPmiPaid = monthlyPmi * numberOfPayments;
            decimal totalHoaPaid = monthlyHoa * numberOfPayments;

            // This method is too complex to extract easily:
            // - Too many local variables (15+)
            // - Variables depend on each other in complex ways
            // - Can't use Replace Temp with Query easily (calculations are expensive)
            // - Can't easily group parameters (they're all needed)

            return new MortgageResult
            {
                MonthlyPayment = totalMonthlyPayment,
                TotalInterestPaid = totalInterestPaid,
                TotalPrincipalPaid = totalPrincipalPaid,
                TotalTaxPaid = totalTaxPaid,
                TotalInsurancePaid = totalInsurancePaid,
                TotalPmiPaid = totalPmiPaid,
                TotalHoaPaid = totalHoaPaid,
                TotalPaid = totalPaid,
                Schedule = schedule
            };
        }
    }

    public class MortgageResult
    {
        public decimal MonthlyPayment { get; set; }
        public decimal TotalInterestPaid { get; set; }
        public decimal TotalPrincipalPaid { get; set; }
        public decimal TotalTaxPaid { get; set; }
        public decimal TotalInsurancePaid { get; set; }
        public decimal TotalPmiPaid { get; set; }
        public decimal TotalHoaPaid { get; set; }
        public decimal TotalPaid { get; set; }
        public List<PaymentDetail> Schedule { get; set; }
    }

    public class PaymentDetail
    {
        public int Month { get; set; }
        public decimal PrincipalPayment { get; set; }
        public decimal InterestPayment { get; set; }
        public decimal PropertyTax { get; set; }
        public decimal Insurance { get; set; }
        public decimal PMI { get; set; }
        public decimal HOA { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal RemainingBalance { get; set; }
    }
}
