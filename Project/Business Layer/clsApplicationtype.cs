using Data_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
   public class clsApplicationtype
    {

       public string Title { get; set; }
        public int ID { get; set; }
      public   decimal Fees { get; set; }
      private clsApplicationtype(string title,int id,decimal fees)
        {
            Title=title;
            ID = id;
            Fees = fees;
        }
      public static  DataTable GetAllApplicationTypes()
        {
            return ApplicationTypeData.GetAllApplicationTypes();
        }

       private bool _Update()
       {
            return Data_Layer.ApplicationTypeData.UpdateApplicationType(ID, Title, Fees);

        }

        public bool save()
        {
            return _Update();
        }

       public static clsApplicationtype Find(int id)
        {
            string title = "";
            decimal fees = 0;
            if (Data_Layer.ApplicationTypeData.FindApplicationTypeByID(id,ref title,ref fees))
            {
                return new clsApplicationtype(title, id, fees);
            }
            return null;
        }

















    }
}
