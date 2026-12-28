using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace OnboardingERPLN.ViewModels
{
    public class CustomerStep3
    {
        public int Id { get; set; }

        public decimal? Seucirty_Deposit { get; set; }

        public string DDNo_UTRNo { get; set; }

        [Required(ErrorMessage = "Please enter benificiary name")]
        public string Benificiary_name { get; set; }

        public string Bank_name { get; set; }

        public HttpPostedFileBase BankFile { get; set; }
        public string BankFileName { get; set; }

        public string Branch_name_Add { get; set; }

        public string Account_no { get; set; }

        public decimal? MICR_code { get; set; }

        public string IFSC_RTGS_code { get; set; }

        [Required(ErrorMessage = "Please enter date")]
        public decimal? Date { get; set; }
        public bool IsMain { get; set; }
        public bool IsExport { get; set; }
    }
}