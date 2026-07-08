using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sunny.UI;
using cMainModel;


namespace cUserForm
{
    public class cUserForm : iUserForm
    {
        public static Setting setting;
        public UIPage LoadStartForm()
        {
            setting = new Setting();
            setting = setting.Load();
            cMainModel.cMainModel.Saveevent += setting.Save;
            return new Form1();
        }
    }
}
