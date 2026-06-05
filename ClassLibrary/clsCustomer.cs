using System;

namespace ClassLibrary
{
    public class clsCustomer
    {
        private int mCustomerId;
        private string mCustomerName;
        private string mCustomerEmail;
        private string mCustomerPhone;
        private string mCustomerAddress;
        private DateTime mDateAdded;
        private bool mActive;

        public int CustomerId
        {
            get { return mCustomerId; }
            set { mCustomerId = value; }
        }

        public string CustomerName
        {
            get { return mCustomerName; }
            set { mCustomerName = value; }
        }

        public string CustomerEmail
        {
            get { return mCustomerEmail; }
            set { mCustomerEmail = value; }
        }

        public string CustomerPhone
        {
            get { return mCustomerPhone; }
            set { mCustomerPhone = value; }
        }

        public string CustomerAddress
        {
            get { return mCustomerAddress; }
            set { mCustomerAddress = value; }
        }

        public DateTime DateAdded
        {
            get { return mDateAdded; }
            set { mDateAdded = value; }
        }

        public bool Active
        {
            get { return mActive; }
            set { mActive = value; }
        }

        public bool Find(int CustomerId)
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@CustomerId", CustomerId);
            DB.Execute("sproc_tblCustomer_FilterByCustomerId");

            if (DB.Count == 1)
            {
                mCustomerId = Convert.ToInt32(DB.DataTable.Rows[0]["CustomerId"]);
                mCustomerName = Convert.ToString(DB.DataTable.Rows[0]["CustomerName"]);
                mCustomerEmail = Convert.ToString(DB.DataTable.Rows[0]["CustomerEmail"]);
                mCustomerPhone = Convert.ToString(DB.DataTable.Rows[0]["CustomerPhone"]);
                mCustomerAddress = Convert.ToString(DB.DataTable.Rows[0]["CustomerAddress"]);
                mDateAdded = Convert.ToDateTime(DB.DataTable.Rows[0]["DateAdded"]);
                mActive = Convert.ToBoolean(DB.DataTable.Rows[0]["Active"]);

                return true;
            }
            else
            {
                return false;
            }
        }

        public string Valid(string customerName, string customerEmail, string customerPhone, string customerAddress, string dateAdded)
        {
            string Error = "";

            if (customerName.Length == 0)
            {
                Error += "The customer name may not be blank. ";
            }

            if (customerName.Length > 50)
            {
                Error += "The customer name must be less than 50 characters. ";
            }

            if (customerEmail.Length == 0)
            {
                Error += "The customer email may not be blank. ";
            }

            if (customerEmail.Length > 50)
            {
                Error += "The customer email must be less than 50 characters. ";
            }

            if (!customerEmail.Contains("@"))
            {
                Error += "The customer email must contain @. ";
            }

            if (customerPhone.Length == 0)
            {
                Error += "The customer phone may not be blank. ";
            }

            if (customerPhone.Length > 20)
            {
                Error += "The customer phone must be less than 20 characters. ";
            }

            if (customerAddress.Length == 0)
            {
                Error += "The customer address may not be blank. ";
            }

            if (customerAddress.Length > 100)
            {
                Error += "The customer address must be less than 100 characters. ";
            }

            DateTime dateTemp;
            if (DateTime.TryParse(dateAdded, out dateTemp) == false)
            {
                Error += "The date added must be a valid date. ";
            }
            else
            {
                if (dateTemp < DateTime.Now.Date.AddYears(-10))
                {
                    Error += "The date added cannot be more than 10 years in the past. ";
                }

                if (dateTemp > DateTime.Now.Date.AddYears(1))
                {
                    Error += "The date added cannot be more than 1 year in the future. ";
                }
            }

            return Error;
        }
    }
}