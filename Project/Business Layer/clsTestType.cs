using Data_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
   public class clsTestType
    {
        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };

        public string Title { get; set; }
        public enTestType ID { set; get; }
        public string Description { get; set; }
        public decimal Fees { get; set; }
        private clsTestType(string title, enTestType id, string description, decimal fees)
        {
            Title = title;
            ID = id;
            Fees = fees;
             Description= description;
        }
        public static DataTable GetAllTestTypes()
        {
            return Data_Layer.TestTypeData.GetAllTestTypes();
        }

        public static clsTestType Find(enTestType id)
        {
            string description = "";
            decimal fees = 0;
            string title = "";
            if (Data_Layer.TestTypeData.FindTestTypeByID((int)id,ref title, ref description,ref fees))
            {
                return new clsTestType(title,id, description, fees);
            }
            return null;
        }
        private bool _Update()
        {
            return Data_Layer.TestTypeData.UpdateTestType((int)ID, Title, Description, Fees);
        }


        public bool Save()
        {
            return _Update();
        }













    }
}
