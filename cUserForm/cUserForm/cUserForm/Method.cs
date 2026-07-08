using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace cUserForm
{
    public static class Method
    {

        /// <summary>
        /// 求解Ra，Rb的值
        /// </summary>
        /// <param name="x">激光点集中的所有X坐标</param>
        /// <param name="y">激光点集中的所有Y坐标</param>
        /// <param name="z">激光点集中的所有Z坐标</param>
        /// <param name="Ra">得到的Ra角度</param>
        /// <param name="Rb">得到的Rb角度</param>
        /// <returns>正常返回True，异常返回False</returns>
        public static bool RaRb(float[] x, float[] y, float[] z, out double Ra, out double Rb)
        {
            try
            {
                //计算出平面方程
                float[] TestPlane = Plane(x, y, z, x.Length);

                // 平面方程的系数
                double A = TestPlane[0], B = TestPlane[1], C = 1;

                // 计算法向量的长度
                double magnitude = Math.Sqrt(A * A + B * B + C * C);

                // 计算与坐标轴的夹角（以弧度表示）
                double angleX = Math.Acos(A / magnitude);
                double angleY = Math.Acos(B / magnitude);
                double angleZ = Math.Acos(C / magnitude);

                // 将弧度转换为度
                double angleXDegrees = angleX * (180 / Math.PI);
                double angleYDegrees = angleY * (180 / Math.PI);
                double angleZDegrees = angleZ * (180 / Math.PI);


                Ra = Math.Round(angleXDegrees, 4);
                Rb = Math.Round(angleYDegrees, 4);
                return true;
            }
            catch (Exception)
            {
                Ra = 0;
                Rb = 0;
                return false;
            }

        }

        /// <summary>
        /// 求平面夹角
        /// </summary>
        /// <param name="plane1">平面A</param>
        /// <param name="plane2">平面B</param>
        /// <returns>返回两平面夹角</returns>
        public static double PlaneAngel(float[] plane1, float[] plane2)
        {

            double A1 = plane1[0];
            double B1 = plane1[1];
            double C1 = 1;

            double A2 = plane2[0];
            double B2 = plane2[1];
            double C2 = 1;

            double Angle = Math.Acos(Math.Abs(A1 * A2 + B1 * B2 + C1 * C2) / (Math.Pow(Math.Pow(A1, 2) + Math.Pow(B1, 2) + Math.Pow(C1, 2), 0.5) * Math.Pow(Math.Pow(A2, 2) + Math.Pow(B2, 2) + Math.Pow(C2, 2), 0.5)));
            Angle = Angle * 180 / Math.PI; // * (float)Pixelmm.D;

            return Angle;

        }

        /// <summary>
        /// 求拟合平面
        /// </summary>
        /// <param name="x">x坐标</param>
        /// <param name="y">y坐标</param>
        /// <param name="z">z坐标</param>
        /// <param name="docCount">计算点数</param>
        /// <return name="a">x系数、y系数、常数</return>//z的系数为1
        public static float[] Plane(float[] x, float[] y, float[] z, int docCount)
        {
            float[] a = new float[3] { 0, 0, 0 };
            if (docCount < 3) return a;
            double xi = 0; double yi = 0; double zi = 0;
            double xi_xi = 0; double yi_yi = 0; double zi_zi = 0;
            double xi_yi = 0; double xi_zi = 0; double yi_zi = 0;
            #region  矩阵方程对角线求法            
            for (int i = 0; i < docCount; i++)
            {
                xi = xi + x[i];
                yi = yi + y[i];
                zi = zi + z[i];
                xi_xi = xi_xi + x[i] * x[i];
                yi_yi = yi_yi + y[i] * y[i];
                zi_zi = zi_zi + z[i] * z[i];
                xi_yi = xi_yi + x[i] * y[i];
                xi_zi = xi_zi + x[i] * z[i];
                yi_zi = yi_zi + y[i] * z[i];
            }
            //MessageBox.Show((xi_xi * yi_yi * docCount + xi_yi * yi * xi + xi_yi * yi * xi).ToString());
            //MessageBox.Show((xi * yi_yi * xi + xi_yi * xi_yi * docCount + yi * yi * xi_xi).ToString());
            //double D =  (xi * yi_yi * xi + xi_yi * xi_yi * docCount + yi * yi * xi_xi)- (xi_xi * yi_yi * docCount + xi_yi * yi * xi + xi_yi * yi * xi) ;
            double D = (xi_xi * yi_yi * docCount + xi_yi * yi * xi + xi_yi * yi * xi) - (xi * yi_yi * xi + xi_yi * xi_yi * docCount + yi * yi * xi_xi);
            double Dx = (xi_zi * yi_yi * docCount + xi_yi * yi * zi + yi_zi * yi * xi) - (xi * yi_yi * zi + xi_yi * yi_zi * docCount + yi * yi * xi_zi);
            double Dy = (xi_xi * yi_zi * docCount + xi_zi * yi * xi + xi_yi * zi * xi) - (xi * yi_zi * xi + xi_zi * xi_yi * docCount + yi * zi * xi_xi);
            double Dc = (xi_xi * yi_yi * zi + xi_yi * yi_zi * xi + xi_yi * yi * xi_zi) - (xi_zi * yi_yi * xi + xi_yi * xi_yi * zi + yi_zi * yi * xi_xi);
            a[0] = (float)(Dx / D);    //x坐标系数
            a[1] = (float)(Dy / D);    //y坐标系数
            a[2] = (float)(Dc / D);    //常数
            #endregion
            return a;
        }

        /// <summary>
        /// 读取上激光的4个高度值
        /// </summary>
        /// <param name="A">激光头1的数值</param>
        /// <param name="B">激光头2的数值</param>
        /// <param name="C">激光头3的数值</param>
        /// <param name="D">激光头4的数值</param>
        public static bool ReadUpLaser(out float[] x, out float[] y, out float[] z)
        {
            x = new float[0];
            y = new float[0];
            z = new float[0];

            try
            {
                //从基恩士控制器读取4个高度数据



                cMainModel.Setting.ListCommunicationBase["上激光"].Write("MM,0,11110000");
                string Info = "";
                while (Info == "")
                {
                    Info = cMainModel.Setting.ListCommunicationBase["上激光"].Read();
                    Thread.Sleep(5);
                }
                string[] temp = Info.Split(',');


                float A = Convert.ToSingle(temp[1]);
                float B = Convert.ToSingle(temp[2]);
                float C = Convert.ToSingle(temp[3]);
                float D = Convert.ToSingle(temp[4]);





                int num = 0;
                if (cUserForm.setting.EnUp1) { num++; }
                if (cUserForm.setting.EnUp2) { num++; }
                if (cUserForm.setting.EnUp3) { num++; }
                if (cUserForm.setting.EnUp4) { num++; }

                if (num >= 3)
                {
                    x = new float[num];
                    y = new float[num];
                    z = new float[num];
                    int n = 0;
                    if (cUserForm.setting.EnUp1)
                    {
                        x[n] = Convert.ToSingle(cUserForm.setting.Up1_X);
                        y[n] = Convert.ToSingle(cUserForm.setting.Up1_Y);
                        z[n] = Convert.ToSingle(A);
                        n++;
                    }
                    if (cUserForm.setting.EnUp2)
                    {
                        x[n] = Convert.ToSingle(cUserForm.setting.Up2_X);
                        y[n] = Convert.ToSingle(cUserForm.setting.Up2_Y);
                        z[n] = Convert.ToSingle(B);
                        n++;
                    }
                    if (cUserForm.setting.EnUp3)
                    {
                        x[n] = Convert.ToSingle(cUserForm.setting.Up3_X);
                        y[n] = Convert.ToSingle(cUserForm.setting.Up3_Y);
                        z[n] = Convert.ToSingle(C);
                        n++;
                    }
                    if (cUserForm.setting.EnUp4)
                    {
                        x[n] = Convert.ToSingle(cUserForm.setting.Up4_X);
                        y[n] = Convert.ToSingle(cUserForm.setting.Up4_Y);
                        z[n] = Convert.ToSingle(D);
                    }
                }
                else
                {
                    return false;
                }


                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        /// <summary>
        /// 读取下激光的4个高度值
        /// </summary>
        /// <param name="A">激光头1的数值</param>
        /// <param name="B">激光头2的数值</param>
        /// <param name="C">激光头3的数值</param>
        /// <param name="D">激光头4的数值</param>
        public static bool ReadDownLaser(out float[] x, out float[] y, out float[] z)
        {
            x = new float[0];
            y = new float[0];
            z = new float[0];

            try
            {
                cMainModel.Setting.ListCommunicationBase["下激光"].Write("MM,0,11110000");
                string Info = "";
                while (Info == "")
                {
                    Info = cMainModel.Setting.ListCommunicationBase["下激光"].Read();
                    Thread.Sleep(5);
                }
                string[] temp = Info.Split(',');


                float A = Convert.ToSingle(temp[1]);
                float B = Convert.ToSingle(temp[2]);
                float C = Convert.ToSingle(temp[3]);
                float D = Convert.ToSingle(temp[4]);





                int num = 0;
                if (cUserForm.setting.EnDown1) { num++; }
                if (cUserForm.setting.EnDown2) { num++; }
                if (cUserForm.setting.EnDown3) { num++; }
                if (cUserForm.setting.EnDown4) { num++; }

                if (num >= 3)
                {
                    x = new float[num];
                    y = new float[num];
                    z = new float[num];
                    int n = 0;
                    if (cUserForm.setting.EnDown1)
                    {
                        x[n] = Convert.ToSingle(cUserForm.setting.Down1_X);
                        y[n] = Convert.ToSingle(cUserForm.setting.Down1_Y);
                        z[n] = Convert.ToSingle(A);
                        n++;
                    }
                    if (cUserForm.setting.EnDown2)
                    {
                        x[n] = Convert.ToSingle(cUserForm.setting.Down2_X);
                        y[n] = Convert.ToSingle(cUserForm.setting.Down2_Y);
                        z[n] = Convert.ToSingle(B);
                        n++;
                    }
                    if (cUserForm.setting.EnDown3)
                    {
                        x[n] = Convert.ToSingle(cUserForm.setting.Down3_X);
                        y[n] = Convert.ToSingle(cUserForm.setting.Down3_Y);
                        z[n] = Convert.ToSingle(C);
                        n++;
                    }
                    if (cUserForm.setting.EnDown4)
                    {
                        x[n] = Convert.ToSingle(cUserForm.setting.Down4_X);
                        y[n] = Convert.ToSingle(cUserForm.setting.Down4_Y);
                        z[n] = Convert.ToSingle(D);
                    }
                }
                else
                {
                    return false;
                }


                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        /// <summary>
        /// 上激光头位置清零
        /// </summary>
        public static void ResetUpLaser()
        {
            //基恩士控制器读取4个高度数据归0 
            cMainModel.Setting.ListCommunicationBase["上激光"].Write("RM,11110000");
            string Info = "";
            while (Info == "")
            {
                Info = cMainModel.Setting.ListCommunicationBase["上激光"].Read();
                Thread.Sleep(5);
            }
        }

        /// <summary>
        /// 下激光头位置清零
        /// </summary>
        public static void ResetDownLaser()
        {
            //基恩士控制器读取4个高度数据归0 
            cMainModel.Setting.ListCommunicationBase["下激光"].Write("RM,11110000");
            string Info = "";
            while (Info == "")
            {
                Info = cMainModel.Setting.ListCommunicationBase["下激光"].Read();
                Thread.Sleep(5);
            }
        }


        public static void ReadThicknessLaser(out float Up,out float Down)
        {

            //从基恩士控制器读取4个高度数据
            cMainModel.Setting.ListCommunicationBase["测厚激光"].Write("MM,0,11110000");
            string Info = "";
            while (Info == "")
            {
                Info = cMainModel.Setting.ListCommunicationBase["测厚激光"].Read();
                Thread.Sleep(5);
            }
            string[] temp = Info.Split(',');


             Up = Convert.ToSingle(temp[1]);
            float B = Convert.ToSingle(temp[2]);
            float C = Convert.ToSingle(temp[3]);
             Down = Convert.ToSingle(temp[4]);

        }


    }
}
