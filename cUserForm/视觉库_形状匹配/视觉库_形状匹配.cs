using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sunny.UI;
using ViewControl;
using cMainModel;
using System.Windows.Forms;
using HalconDotNet;
using System.IO;

namespace 视觉库_形状匹配
{
    [Serializable]
    public class 视觉库_形状匹配 : VisionTaskBase
    {


        public Setting setting;



        [NonSerialized]
        public 窗口 FormSetting;
        [NonSerialized]
        public HObject himage;

        [NonSerialized]
        HTuple ModelId, HomMat;


        public override bool Init()
        {
            try
            {
                if (setting == null)
                {
                    setting = new Setting();
                }

                if (setting.ListROI == null)
                {
                    setting.ListROI = new List<ROI>();
                }
                if (setting.FindModelROI == null)
                {
                    setting.FindModelROI = new List<string>();
                }
                if (setting.setFontOK == null)
                {
                    setting.setFontOK = new cSetFont();
                }
                if (setting.setFontNG == null)
                {
                    setting.setFontNG = new cSetFont();
                }

                LoadModelPar(cMainModel.cMainModel.setting.SystemSettingFolder + "\\产品\\" + cMainModel.cMainModel.setting.ProductName + "\\视觉参数\\" + base.VisionTaskName + "\\" + base.ToolName + "\\");

                HOperatorSet.GenEmptyObj(out himage);
                AddVisionOutPut("输入图像", himage);
                foreach (string item in setting.FindModelROI)
                {
                    AddVisionOutPut(item, true);
                    AddVisionOutPut(item, true);
                    AddVisionOutPut(item + "_变换矩阵", HomMat);
                    AddVisionOutPut(item + "_X", 0);
                    AddVisionOutPut(item + "_Y", 0);
                    AddVisionOutPut(item + "_角度", 0);

                }

                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        public override bool Save()
        {
            try
            {
                SaveModelPar(cMainModel.cMainModel.setting.SystemSettingFolder + "\\产品\\" + cMainModel.cMainModel.setting.ProductName + "\\视觉参数\\" + base.VisionTaskName + "\\" + base.ToolName + "\\");


            }
            catch
            {
            }
            return true;
        }

        public void SaveModelPar(string Folder)
        {

            try
            {
                if (Directory.Exists(Folder) == false)
                {
                    Directory.CreateDirectory(Folder);
                }

                HOperatorSet.WriteShapeModel(ModelId, Folder + "\\Model");


            }
            catch (Exception ex)
            {
                //MessageBox.Show("模板参数保存失败！");
            }





        }
        public void LoadModelPar(string Folder)
        {
            try
            {

                HOperatorSet.ReadShapeModel(Folder + "\\Model", out ModelId);



            }
            catch
            {

            }

        }

        public override void ShowForm()
        {
            try
            {
                //if (FormSetting == null)
                //{
                FormSetting = new 窗口(this);
                //}
                if (setting == null)
                {
                    setting = new Setting();
                }
                if (setting.ListROI == null)
                {
                    setting.ListROI = new List<ROI>();
                }
                if (setting.FindModelROI == null)
                {
                    setting.FindModelROI = new List<string>();
                }
                FormSetting.ShowDialog();

            }
            catch (Exception)
            {


            }



        }

        public override bool RunTool(HalconView halconView)
        {

            try
            {
                //HSystem.SetSystem("flush_graphic", "false");
                Result = true;
                if (VisionOutPut == null)
                {
                    VisionOutPut = new Dictionary<string, dynamic>();
                }
                VisionOutPut.Clear();

                int i = 0;
                bool Find = false;
                foreach (VisionTaskBase item in cMainModel.cMainModel.MainVision.DicListVisionTask[setting.ImageFrom.FromVisionTaskName])
                {
                    if (item.ToolName == setting.ImageFrom.FromVisionToolName)
                    {
                        Find = true;
                        break;
                    }
                    i++;
                }
                if (Find)
                {
                    if (cMainModel.cMainModel.MainVision.DicListVisionTask[setting.ImageFrom.FromVisionTaskName][i].VisionOutPut.ContainsKey(setting.ImageFrom.FromVisionToolOutPutName))
                    {
                        if (cMainModel.cMainModel.MainVision.DicListVisionTask[setting.ImageFrom.FromVisionTaskName][i].VisionOutPut[setting.ImageFrom.FromVisionToolOutPutName] != null)
                        {
                            himage = cMainModel.cMainModel.MainVision.DicListVisionTask[setting.ImageFrom.FromVisionTaskName][i].VisionOutPut[setting.ImageFrom.FromVisionToolOutPutName];
                        }
                    }


                    if (setting.FindModelROI.Count == 0)
                    {
                        Result = false;
                        return false;
                    }

                    double x = 0, y = 0, a = 0,s=0;
                    double[] x_s = null;
                    double[] y_s = null;
                    double[] a_s = null;
                    double[] s_s = null;
                    foreach (string item in setting.FindModelROI)
                    {
                        int j = 0;
                        foreach (ROI temp in setting.ListROI)
                        {
                            if (temp.ROIName == item)
                            {
                                break;
                            }
                            j++;
                        }



                        //模板匹配
                        if (setting._Result)
                        {
                            if (!FindShapeModel(himage, setting.ListROI[j].Region, ref y, ref x, ref a,ref s, ref x_s, ref y_s, ref a_s,ref s_s, halconView))
                            {
                                AddVisionOutPut(item, true);
                                if (setting.setFontOK.Show)
                                {
                                    halconView.AddMeaage(setting.ListROI[j].ROIName + " X:" + x.ToString("f1") + " Y:" + y.ToString("f1") + " A:" + a.ToString("f2")+"分数："+ s.ToString("f2"), setting.setFontOK.Size, setting.setFontOK.Y, setting.setFontOK.X, setting.setFontOK.color.Name.ToString());
                                }
                            }
                            else
                            {
                                if (setting.setFontNG.Show)
                                {
                                    halconView.AddMeaage(setting.ListROI[j].ROIName + " 定位NG", setting.setFontNG.Size, setting.setFontNG.Y, setting.setFontNG.X, setting.setFontNG.color.Name.ToString());
                                }

                                AddVisionOutPut(item, false);
                                Result = false;
                            }
                        }
                        else
                        {
                            if (FindShapeModel(himage, setting.ListROI[j].Region, ref y, ref x, ref a,ref s, ref y_s, ref x_s, ref a_s,ref s_s, halconView))
                            {
                                AddVisionOutPut(item, true);
                                AddVisionOutPut(item + "_变换矩阵", HomMat);
                                AddVisionOutPut(item + "_X", x);
                                AddVisionOutPut(item + "_Y", y);
                                AddVisionOutPut(item + "_角度", a);
                                AddVisionOutPut(item + "_分数", s);

                                AddVisionOutPut(item + "_X数组", x_s);
                                AddVisionOutPut(item + "_Y数组", y_s);
                                AddVisionOutPut(item + "_角度数组", a_s);
                                AddVisionOutPut(item + "_分数数组", s_s);
                                AddVisionOutPut(item + "数量", x_s.Length);

                                Cx_Pos cx_Pos = new Cx_Pos();
                                cx_Pos.X = x;
                                cx_Pos.Y = y;
                                AddVisionOutPut(item + "_中心点", cx_Pos);

                                if (setting.setFontOK.Show)
                                {
                                    for (int k = 0; k < x_s.Length; k++)
                                    {
                                        halconView.AddMeaage(setting.ListROI[j].ROIName + " X:" + x_s[k].ToString("f1") + " Y:" + y_s[k].ToString("f1") + " A:" + a_s[k].ToString("f2"), setting.setFontOK.Size, setting.setFontOK.Y, setting.setFontOK.X, setting.setFontOK.color.Name.ToString());
                                    }
                                    
                                }


                            }
                            else
                            {
                                if (setting.setFontNG.Show)
                                {
                                    halconView.AddMeaage(setting.ListROI[j].ROIName + " 定位NG", setting.setFontNG.Size, setting.setFontNG.Y, setting.setFontNG.X, setting.setFontNG.color.Name.ToString());
                                }

                                AddVisionOutPut(item, false);
                                Result = false;
                            }
                        }

                    }
                }



                //HSystem.SetSystem("flush_graphic", "true");
                //halconView.Refresh();
                halconView.BeginInvoke(new Action(() => { halconView.Refresh(); }));
                return Result;
            }
            catch (Exception ex)
            {
                Result = false;
                //HSystem.SetSystem("flush_graphic", "true");
                //halconView.Refresh();
                return false;
            }



        }
        public bool open_Image(string FileName, HalconView hWindowControl)
        {

            HObject Image = himage;
            try
            {
                HOperatorSet.GenEmptyObj(out Image);
                Image.Dispose();
                HOperatorSet.ReadImage(out Image, FileName);
                hWindowControl.DispImage(Image);
                hWindowControl.FitImage();

                himage = Image;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public void CreateShapeModel(HObject Image, HObject ModelRegion, HalconView hWindowControl)
        {
            HObject ho_ImageReduced1, ho_ModelContours, ho_TransContours;
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_TransContours);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            try
            {

                HTuple hv_ModelRow = null, hv_ModelColumn = null, hv_ModelAngle = null, hv_ModelScore = null;
                HTuple hv_MatchingObjIdx = null, hv_HomMat = new HTuple();

                HOperatorSet.SetDraw(hWindowControl.HWindowControl.HalconWindow, "margin");
                HOperatorSet.SetColor(hWindowControl.HWindowControl.HalconWindow, "red");
                HOperatorSet.SetLineWidth(hWindowControl.HWindowControl.HalconWindow, 1);
                HOperatorSet.ReduceDomain(Image, ModelRegion, out ho_ImageReduced1);




                HTuple numLevels = null;
                if (setting.AutoNumLevels)
                {
                    numLevels = "auto";
                }
                else
                {
                    numLevels = setting.NumLevels;
                }

                HTuple AngleStep = null;
                if (setting.AutoAngleStep)
                {
                    AngleStep = "auto";
                }
                else
                {
                    AngleStep = setting.AngleStep;
                }
                HTuple MinContrast = null;
                if (setting.AutoMinContrast)
                {
                    MinContrast = "auto";
                }
                else
                {
                    MinContrast = setting.MinContrast;
                }

                HTuple Contrast = null;
                if (setting.AutoContrast)
                {
                    Contrast = "auto";
                }
                else
                {
                    Contrast = ((new HTuple(setting.Contrast1)).TupleConcat(setting.Contrast2)).TupleConcat(setting.Contrast3);
                }


                HTuple Optimization = null;
                if (setting.Optimization == "auto")
                {
                    Optimization = "auto";
                }
                else
                {
                    Optimization = (new HTuple(setting.Optimization)).TupleConcat(setting.Pregeneration);
                }



                HOperatorSet.CreateShapeModel(ho_ImageReduced1, numLevels, (new HTuple(setting.AngleStart)).TupleRad()
           , (new HTuple(setting.AngleExtent)).TupleRad(), (new HTuple(setting.AngleStep)).TupleRad(), Optimization, setting.Metric, Contrast, MinContrast, out ModelId);






                HOperatorSet.GetShapeModelContours(out ho_ModelContours, ModelId, 1);
                HOperatorSet.FindShapeModel(Image, ModelId, (new HTuple(setting.AngleStart)).TupleRad(),
           (new HTuple(setting.AngleExtent)).TupleRad(), setting.MinScore, 1, 0, "least_squares", (new HTuple(5)).TupleConcat(
           1), 0.75, out hv_ModelRow, out hv_ModelColumn, out hv_ModelAngle, out hv_ModelScore);


                for (hv_MatchingObjIdx = 0; (int)hv_MatchingObjIdx <= (int)((new HTuple(hv_ModelScore.TupleLength()
       )) - 1); hv_MatchingObjIdx = (int)hv_MatchingObjIdx + 1)
                {
                    HOperatorSet.HomMat2dIdentity(out hv_HomMat);
                    HOperatorSet.HomMat2dRotate(hv_HomMat, hv_ModelAngle.TupleSelect(hv_MatchingObjIdx),
                        0, 0, out hv_HomMat);
                    HOperatorSet.HomMat2dTranslate(hv_HomMat, hv_ModelRow.TupleSelect(hv_MatchingObjIdx),
                        hv_ModelColumn.TupleSelect(hv_MatchingObjIdx), out hv_HomMat);
                    ho_TransContours.Dispose();
                    HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_TransContours,
                        hv_HomMat);
                    // HOperatorSet.DispObj(ho_TransContours, hWindowControl.HalconWindow);
                    hWindowControl.DispObject(ho_TransContours);
                }

                setting.dModelRow = hv_ModelRow;
                setting.dModelColumn = hv_ModelColumn;
                setting.dModelAngle = hv_ModelAngle;

                ho_ImageReduced1.Dispose();
                ho_ModelContours.Dispose();
                ho_TransContours.Dispose();
            }
            catch (Exception ex1)
            {
                ho_ImageReduced1.Dispose();
                ho_ModelContours.Dispose();
                ho_TransContours.Dispose();

            }


        }

        public bool FindShapeModel(HObject Image, HObject FindRegion, ref double Row, ref double Column, ref double Angle,ref double Score, ref double[] Rows, ref double[] Columns, ref double[] Angles, ref double[] Scores, HalconView hWindowControl)
        {
            bool findOK = false;
            HTuple hv_ModelRow = null, hv_ModelColumn = null, hv_ModelAngle = null, hv_ModelScore = null, deg = null;
            HTuple hv_MatchingObjIdx = null, hv_HomMat = new HTuple();
            HObject ho_ImageReduced1, ho_TransContours, ho_ModelContours;
            HOperatorSet.SetSystem("border_shape_models", "false");
            HOperatorSet.SetDraw(hWindowControl.HWindowControl.HalconWindow, "margin");
            HOperatorSet.SetColor(hWindowControl.HWindowControl.HalconWindow, "green");
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_TransContours);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            ho_ImageReduced1.Dispose();
            try
            {
                HOperatorSet.ReduceDomain(Image, FindRegion, out ho_ImageReduced1);
                if (setting.showFindRegion)
                {
                    //HOperatorSet.DispObj(FindRegion, hWindowControl.HalconWindow);
                    hWindowControl.DispObject(FindRegion, "green");

                }
                HOperatorSet.FindShapeModel(ho_ImageReduced1, ModelId, (new HTuple(setting.AngleStart)).TupleRad(),
               (new HTuple(setting.AngleExtent)).TupleRad(), setting.MinScore, setting.NumMatches, setting.MaxOverlap, setting.SubPixel, setting.NumLevels, setting.Greediness, out hv_ModelRow, out hv_ModelColumn, out hv_ModelAngle, out hv_ModelScore);


                HOperatorSet.GetShapeModelContours(out ho_ModelContours, ModelId, 1);

                for (hv_MatchingObjIdx = 0; (int)hv_MatchingObjIdx <= (int)((new HTuple(hv_ModelScore.TupleLength()
                        )) - 1); hv_MatchingObjIdx = (int)hv_MatchingObjIdx + 1)
                {
                    HOperatorSet.HomMat2dIdentity(out hv_HomMat);
                    HOperatorSet.HomMat2dRotate(hv_HomMat, hv_ModelAngle.TupleSelect(hv_MatchingObjIdx),
                        0, 0, out hv_HomMat);
                    HOperatorSet.HomMat2dTranslate(hv_HomMat, hv_ModelRow.TupleSelect(hv_MatchingObjIdx),
                        hv_ModelColumn.TupleSelect(hv_MatchingObjIdx), out hv_HomMat);
                    ho_TransContours.Dispose();
                    HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_TransContours,
                        hv_HomMat);
                    //{[0.999999999998695, -1.61573170920094E-06, 598.00094618149, 1.61573170920094E-06, 0.999999999998695, 4121.50136457109]}
                    HOperatorSet.HomMat2dIdentity(out hv_HomMat);
                    HOperatorSet.HomMat2dTranslate(hv_HomMat, -setting.dModelRow, -setting.dModelColumn, out hv_HomMat);
                    HOperatorSet.HomMat2dRotate(hv_HomMat, hv_ModelAngle.TupleSelect(hv_MatchingObjIdx),
                        0, 0, out hv_HomMat);
                    HOperatorSet.HomMat2dTranslate(hv_HomMat, hv_ModelRow.TupleSelect(hv_MatchingObjIdx),
                        hv_ModelColumn.TupleSelect(hv_MatchingObjIdx), out hv_HomMat);

                    HomMat = hv_HomMat;

                    if ((int)(new HTuple((new HTuple(hv_ModelScore.TupleSelect(hv_MatchingObjIdx).TupleLength())).TupleGreater(0))) != 0 & hv_ModelScore.TupleSelect(hv_MatchingObjIdx) >= setting.MinScore)
                    {

                        if ((int)(new HTuple(hv_ModelScore.TupleSelect(hv_MatchingObjIdx).TupleGreater(setting.MinScore))) != 0)
                        {
                            if (setting.showModel)
                            {
                                //HOperatorSet.DispObj(ho_TransContours, hWindowControl.HalconWindow);
                                hWindowControl.DispObject(ho_TransContours, "green");

                            }

                            HOperatorSet.TupleDeg(hv_ModelAngle, out deg);
                            Row = hv_ModelRow.TupleSelect(hv_MatchingObjIdx).D;
                            Column = hv_ModelColumn.TupleSelect(hv_MatchingObjIdx).D;
                            Angle = deg.TupleSelect(hv_MatchingObjIdx).D;
                            Score = hv_ModelScore.TupleSelect(hv_MatchingObjIdx).D;
                            //if (Angle > 180)
                            //{
                            //    Angle = Angle - 360;
                            //}
                            //if (Angle < -180)
                            //{
                            //    Angle = Angle + 360;
                            //}

                            findOK = true;
                        }
                    }



                }
                if (hv_ModelScore.TupleLength() > 0)
                {
                    Rows = hv_ModelRow.ToDArr();
                    Columns = hv_ModelColumn.ToDArr();
                    Angles = deg.ToDArr();
                    Scores = hv_ModelScore.ToDArr();
                }


                ho_ImageReduced1.Dispose();
                ho_TransContours.Dispose();
                ho_ModelContours.Dispose();
            }
            catch (Exception ex2)
            {
                ho_ImageReduced1.Dispose();
                ho_TransContours.Dispose();
                ho_ModelContours.Dispose();
            }

            return findOK;
        }




    }


    [Serializable]
    public class Setting
    {
        /// <summary>
        /// 工具名称
        /// </summary>
        public string ToolName { get; set; }

        /// <summary>
        /// 图像来源
        /// </summary>
        public string ImageFromVisionToolName { get; set; }
        public string ImageFromVisionToolOutPutName { get; set; }

        public Vision.VisionOutPutPar ImageFrom;


        /// <summary>
        /// ROI集合
        /// </summary>
        public List<ROI> ListROI;

        private Dictionary<string, ROI> temp = new Dictionary<string, ROI>();
        public Dictionary<string, ROI> DicROI
        {
            //get; set;

            get
            {
                if (temp == null)
                {
                    temp = new Dictionary<string, ROI>();
                }
                temp.Clear();
                foreach (ROI item in ListROI)
                {
                    temp.Add(item.ROIName, item);
                }
                return temp;
            }
            set
            {

                temp = value;
                ListROI.Clear();
                foreach (string item in temp.Keys)
                {
                    ListROI.Add(temp[item]);
                }
            }
        }

        /// <summary>
        /// 模板区域名称
        /// </summary>
        public string ModelROIName { get; set; }
        public List<string> FindModelROI { get; set; }


        public double dModelRow;
        public double dModelColumn;
        public double dModelAngle;


        public bool showModel;
        public bool showFindRegion;
        public bool _Result;


        public cSetFont setFontOK;
        public cSetFont setFontNG;

        //public bool showData;
        //public int FontSize = 15;



        /// <summary>
        /// 最小匹配分数
        /// </summary>
        public double MinScore { get; set; } = 0.5;
        /// <summary>
        /// 最大匹配个数
        /// </summary>
        public int NumMatches { get; set; } = 1;

        /// <summary>
        /// 贪心算法数值
        /// </summary>
        public double Greediness { get; set; } = 0.75;
        /// <summary>
        /// 最大重叠数值
        /// </summary>
        public double MaxOverlap { get; set; } = 0.75;
        /// <summary>
        /// 超时时间
        /// </summary>
        public int TimeOut { get; set; } = 3000;

        public string SubPixel { get; set; } = "least_squares";



        /// <summary>
        /// 对比度(低) 0 - 255
        /// </summary>
        public int Contrast1 { get; set; } = 5;
        /// <summary>
        /// 对比度(高) 0 - 255
        /// </summary> 
        public int Contrast2 { get; set; } = 20;
        /// <summary>
        /// 最小组件尺寸 0 - 500
        /// </summary>
        public int Contrast3 { get; set; } = 20;

        /// <summary>
        /// 金字塔的层数，可设为“auto”或1—8的整数
        /// </summary>
        public int NumLevels { get; set; } = 5;
        /// <summary>
        /// 模板旋转的起始角度   -180 - 180
        /// </summary>
        public int AngleStart { get; set; } = 0;
        /// <summary>
        /// 模板旋转角度范围, 0 - 360
        /// </summary>
        public int AngleExtent { get; set; } = 360;
        /// <summary>
        /// 旋转角度的步长， "auto" 或 >=0 and <=pi/16
        /// </summary>
        public double AngleStep { get; set; }
        /// <summary>
        /// 设置模板优化和模板创建方法   'none' 'auto'
        /// </summary>
        public string Optimization { get; set; } = "auto";
        /// <summary>
        /// 是否预处理   'no_pregeneration'  'pregeneration'
        /// </summary>
        public string Pregeneration { get; set; } = "no_pregeneration";

        /// <summary>
        /// 匹配方法设置  'use_polarity' ,'ignore_global_polarity','ignore_local_polarity','ignore_color_polarity'
        /// </summary>
        public string Metric { get; set; } = "use_polarity";

        /// <summary>
        /// 设置最小对比度
        /// </summary>
        public int MinContrast { get; set; } = 3;


        public bool AutoMinContrast { get; set; }
        public bool AutoAngleStep { get; set; }
        public bool AutoContrast { get; set; }
        public bool AutoNumLevels { get; set; }



    }

    [Serializable]
    public class PosSetting
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// ROI类型,圆，矩形，带角度矩形
        /// </summary>
        public string ROIName { get; set; }
        /// <summary>
        /// ROI中心点X坐标
        /// </summary>
        public double X { get; set; }
        /// <summary>
        /// ROI中心点Y坐标
        /// </summary>
        public double Y { get; set; }
        /// <summary>
        /// 值选择（最大值、最小值、均值、中值）
        /// </summary>
        public string Select { get; set; } = "均值";
        /// <summary>
        /// 高度补偿值
        /// </summary>
        public double Offset { get; set; }
        /// <summary>
        /// 输出高度值
        /// </summary>
        public double Z { get; set; }
        /// <summary>
        /// 字体显示位置与ROI中心的X偏差,单位像素
        /// </summary>
        public double FontOffset_X { get; set; } = 10;
        /// <summary>
        /// 字体显示位置与ROI中心的Y偏差,单位像素
        /// </summary>
        public double FontOffset_Y { get; set; } = 10;
        /// <summary>
        /// 字体大小
        /// </summary>
        public double FontSize { get; set; } = 10;
        /// <summary>
        /// 取点时最低阈值
        /// </summary>
        public int MinThreshold { get; set; } = 0;
        /// <summary>
        /// 取点时最高阈值
        /// </summary>
        public int MaxThreshold { get; set; } = 255;
        /// <summary>
        /// 梯度变化
        /// </summary>
        public int ChangeOfgradient { get; set; } = 10;//梯度变化
        /// <summary>
        /// 是否显示点位
        /// </summary>
        public bool ShowPos { get; set; } = true;//是否显示点位

        /// <summary>
        /// 值无效
        /// </summary>
        public bool ValueNull;

        public double AffineTrans_Row, AffineTrans_Column;

    }

    [Serializable]
    public class Plane
    {
        public bool Enable { get; set; } = true;//启用
        public string Name { get; set; }//点位名称
        public double PlaneOffset { get; set; }//平面度补偿数据
        public double MaxPlane { get; set; }//最大平面度
        public double PlaneValue { get; set; }//平面度数值
        public bool Result { get; set; }//结果
        public bool ShowPiontsData { get; set; }//显示点位高度信息
        public bool ShowPlaneData { get; set; }//显示平面度数据信息
        public int ShowMessageRowOffset { get; set; }//平面度数据显示Row方向偏移值
        public int ShowMessageColumnOffset { get; set; }//平面度数据显示Column方向偏移值
        public int ShowMessagefontSize { get; set; } = 15;//平面度数据字体大小
        public List<string> PlanPos { get; set; }//构成平面的点位

        public List<double> Dicstance;//点到面的距离

        public float[] fplane;//平面参数

    }


    [Serializable]
    public class PlaneAngle
    {
        public bool Enable { get; set; } = true;//启用
        public string Name { get; set; }//平面夹角名称
        public string DatumPlane { get; set; }//基准平面名称
        public string MeasuredPlane { get; set; }//被测平面名称
        public double Offset { get; set; }//补偿值 
        public double MaxAngle { get; set; }//最大角度
        public double AngleValue { get; set; }//角度数值
        public bool Result { get; set; }//结果
        public int ShowMessageRowOffset { get; set; }//平面度数据显示Row方向偏移值
        public int ShowMessageColumnOffset { get; set; }//平面度数据显示Column方向偏移值
        public int ShowMessagefontSize { get; set; } = 20;//平面度数据字体大小


    }


}
