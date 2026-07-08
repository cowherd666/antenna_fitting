using cMainModel;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace cUserForm
{
    public class cUserForm : iUserForm
    {
        public static Form1 form1;
        public static Setting setting;
        public UIPage LoadStartForm()
        {
            setting = new Setting();
            cMainModel.cMainModel.Saveevent += setting.Save;
            form1= new Form1();
            return form1;
        }



    }
}
