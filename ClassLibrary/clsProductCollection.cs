using System;
using System.Collections.Generic;

namespace ClassLibrary
{
    public class clsProductCollection
    {
        private List<clsProduct> mProductList = new List<clsProduct>();
        private clsProduct mThisProduct = new clsProduct();

        public clsProductCollection()
        {
            clsDataConnection DB = new clsDataConnection();
            DB.AddParameter("@ProductName", "");
            DB.Execute("sproc_tblProduct_FilterByProductName");
            PopulateArray(DB);
        }

        public List<clsProduct> ProductList
        {
            get { return mProductList; }
            set { mProductList = value; }
        }

        public int Count
        {
            get { return mProductList.Count; }
            set { }
        }

        public clsProduct ThisProduct
        {
            get { return mThisProduct; }
            set { mThisProduct = value; }
        }

        public int Add()
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@ProductName", mThisProduct.ProductName);
            DB.AddParameter("@ProductDescription", mThisProduct.ProductDescription);
            DB.AddParameter("@ProductPrice", mThisProduct.ProductPrice);
            DB.AddParameter("@ProductStock", mThisProduct.ProductStock);
            DB.AddParameter("@DateAdded", mThisProduct.DateAdded);
            DB.AddParameter("@Active", mThisProduct.Active);

            return DB.Execute("sproc_tblProduct_Insert");
        }

        public void Update()
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@ProductId", mThisProduct.ProductId);
            DB.AddParameter("@ProductName", mThisProduct.ProductName);
            DB.AddParameter("@ProductDescription", mThisProduct.ProductDescription);
            DB.AddParameter("@ProductPrice", mThisProduct.ProductPrice);
            DB.AddParameter("@ProductStock", mThisProduct.ProductStock);
            DB.AddParameter("@DateAdded", mThisProduct.DateAdded);
            DB.AddParameter("@Active", mThisProduct.Active);

            DB.Execute("sproc_tblProduct_Update");
        }

        public void Delete()
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@ProductId", mThisProduct.ProductId);

            DB.Execute("sproc_tblProduct_Delete");
        }

        public void ReportByProductName(string productName)
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@ProductName", productName);
            DB.Execute("sproc_tblProduct_FilterByProductName");

            PopulateArray(DB);
        }

        private void PopulateArray(clsDataConnection DB)
        {
            int Index = 0;
            int RecordCount = DB.Count;

            mProductList = new List<clsProduct>();

            while (Index < RecordCount)
            {
                clsProduct Product = new clsProduct();

                Product.ProductId = Convert.ToInt32(DB.DataTable.Rows[Index]["ProductId"]);
                Product.ProductName = Convert.ToString(DB.DataTable.Rows[Index]["ProductName"]);
                Product.ProductDescription = Convert.ToString(DB.DataTable.Rows[Index]["ProductDescription"]);
                Product.ProductPrice = Convert.ToDecimal(DB.DataTable.Rows[Index]["ProductPrice"]);
                Product.ProductStock = Convert.ToInt32(DB.DataTable.Rows[Index]["ProductStock"]);
                Product.DateAdded = Convert.ToDateTime(DB.DataTable.Rows[Index]["DateAdded"]);
                Product.Active = Convert.ToBoolean(DB.DataTable.Rows[Index]["Active"]);

                mProductList.Add(Product);

                Index++;
            }
        }
    }
}