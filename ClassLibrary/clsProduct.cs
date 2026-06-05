using System;

namespace ClassLibrary
{
    public class clsProduct
    {
        private int mProductId;
        private string mProductName;
        private string mProductDescription;
        private decimal mProductPrice;
        private int mProductStock;
        private DateTime mDateAdded;
        private bool mActive;

        public int ProductId
        {
            get { return mProductId; }
            set { mProductId = value; }
        }

        public string ProductName
        {
            get { return mProductName; }
            set { mProductName = value; }
        }

        public string ProductDescription
        {
            get { return mProductDescription; }
            set { mProductDescription = value; }
        }

        public decimal ProductPrice
        {
            get { return mProductPrice; }
            set { mProductPrice = value; }
        }

        public int ProductStock
        {
            get { return mProductStock; }
            set { mProductStock = value; }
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

        public bool Find(int ProductId)
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@ProductId", ProductId);
            DB.Execute("sproc_tblProduct_FilterByProductId");

            if (DB.Count == 1)
            {
                mProductId = Convert.ToInt32(DB.DataTable.Rows[0]["ProductId"]);
                mProductName = Convert.ToString(DB.DataTable.Rows[0]["ProductName"]);
                mProductDescription = Convert.ToString(DB.DataTable.Rows[0]["ProductDescription"]);
                mProductPrice = Convert.ToDecimal(DB.DataTable.Rows[0]["ProductPrice"]);
                mProductStock = Convert.ToInt32(DB.DataTable.Rows[0]["ProductStock"]);
                mDateAdded = Convert.ToDateTime(DB.DataTable.Rows[0]["DateAdded"]);
                mActive = Convert.ToBoolean(DB.DataTable.Rows[0]["Active"]);

                return true;
            }
            else
            {
                return false;
            }
        }

        public string Valid(string productName, string productDescription, string productPrice, string productStock, string dateAdded)
        {
            string Error = "";

            if (productName.Length == 0)
            {
                Error += "The product name may not be blank. ";
            }

            if (productName.Length > 50)
            {
                Error += "The product name must be less than 50 characters. ";
            }

            if (productDescription.Length == 0)
            {
                Error += "The product description may not be blank. ";
            }

            if (productDescription.Length > 100)
            {
                Error += "The product description must be less than 100 characters. ";
            }

            decimal priceTemp;
            if (decimal.TryParse(productPrice, out priceTemp) == false)
            {
                Error += "The product price must be a valid number. ";
            }
            else
            {
                if (priceTemp < 0)
                {
                    Error += "The product price cannot be negative. ";
                }

                if (priceTemp > 10000)
                {
                    Error += "The product price is too high. ";
                }
            }

            int stockTemp;
            if (int.TryParse(productStock, out stockTemp) == false)
            {
                Error += "The product stock must be a valid whole number. ";
            }
            else
            {
                if (stockTemp < 0)
                {
                    Error += "The product stock cannot be negative. ";
                }

                if (stockTemp > 10000)
                {
                    Error += "The product stock is too high. ";
                }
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