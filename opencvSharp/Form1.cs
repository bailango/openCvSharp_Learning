using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace opencvSharp
{
    public partial class Form1 : Form
    {
        // 需要显示的图片
        private Mat currentImage;
        private Mat secondImage; // 用于图像运算的第二张图片

        // 图片显示区域
        private PictureBox originImageBox;
        private PictureBox proceedImageBox;

        // 按钮列表
        private List<Button> operationButtons = new List<Button>();

        public Form1()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            // 创建UI控件
            this.Text = "OpenCvSharp 图像处理工具箱";
            this.Size = new System.Drawing.Size(1000, 800);

            // 原始图片显示区域
            originImageBox = new PictureBox();
            originImageBox.Location = new System.Drawing.Point(20, 20);
            originImageBox.Size = new System.Drawing.Size(450, 450);
            originImageBox.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(originImageBox);

            // 处理后的图片显示区域
            proceedImageBox = new PictureBox();
            proceedImageBox.Location = new System.Drawing.Point(500, 20);
            proceedImageBox.Size = new System.Drawing.Size(450, 450);
            proceedImageBox.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(proceedImageBox);

            // 创建操作按钮
            int startY = 500;
            int buttonWidth = 120;
            int buttonHeight = 30;
            int spacing = 10;

            // 第一列按钮
            CreateButton("加载图像", 20, startY, buttonWidth, buttonHeight, BtnLoad_Click);
            CreateButton("加载第二图", 20, startY + buttonHeight + spacing, buttonWidth, buttonHeight, BtnLoadSecond_Click);
            CreateButton("像素操作", 20, startY + (buttonHeight + spacing) * 2, buttonWidth, buttonHeight, BtnPixelOperation_Click);
            CreateButton("ROI操作", 20, startY + (buttonHeight + spacing) * 3, buttonWidth, buttonHeight, BtnRoiOperation_Click);
            CreateButton("通道分离", 20, startY + (buttonHeight + spacing) * 4, buttonWidth, buttonHeight, BtnChannelOperation_Click);
            CreateButton("缩放", 20, startY + (buttonHeight + spacing) * 5, buttonWidth, buttonHeight, BtnResize_Click);

            // 第二列按钮
            CreateButton("旋转", 150, startY, buttonWidth, buttonHeight, BtnRotate_Click);
            CreateButton("平移", 150, startY + buttonHeight + spacing, buttonWidth, buttonHeight, BtnTranslate_Click);
            CreateButton("翻转", 150, startY + (buttonHeight + spacing) * 2, buttonWidth, buttonHeight, BtnFlip_Click);
            CreateButton("图像加法", 150, startY + (buttonHeight + spacing) * 3, buttonWidth, buttonHeight, BtnAddImages_Click);
            CreateButton("图像减法", 150, startY + (buttonHeight + spacing) * 4, buttonWidth, buttonHeight, BtnSubtractImages_Click);
            CreateButton("图像混合", 150, startY + (buttonHeight + spacing) * 5, buttonWidth, buttonHeight, BtnBlendImages_Click);

            // 第三列按钮
            CreateButton("图像乘法", 280, startY, buttonWidth, buttonHeight, BtnMultiplyImages_Click);
            CreateButton("图像除法", 280, startY + buttonHeight + spacing, buttonWidth, buttonHeight, BtnDivideImages_Click);
            CreateButton("位与运算", 280, startY + (buttonHeight + spacing) * 2, buttonWidth, buttonHeight, BtnBitwiseAnd_Click);
            CreateButton("位或运算", 280, startY + (buttonHeight + spacing) * 3, buttonWidth, buttonHeight, BtnBitwiseOr_Click);
            CreateButton("位非运算", 280, startY + (buttonHeight + spacing) * 4, buttonWidth, buttonHeight, BtnBitwiseNot_Click);
            CreateButton("位异或运算", 280, startY + (buttonHeight + spacing) * 5, buttonWidth, buttonHeight, BtnBitwiseXor_Click);

            // 第四列按钮
            CreateButton("简单阈值", 410, startY, buttonWidth, buttonHeight, BtnThreshold_Click);
            CreateButton("自适应阈值", 410, startY + buttonHeight + spacing, buttonWidth, buttonHeight, BtnAdaptiveThreshold_Click);
            CreateButton("Otsu二值化", 410, startY + (buttonHeight + spacing) * 2, buttonWidth, buttonHeight, BtnOtsuThreshold_Click);
            CreateButton("均值滤波", 410, startY + (buttonHeight + spacing) * 3, buttonWidth, buttonHeight, BtnMeanBlur_Click);
            CreateButton("高斯滤波", 410, startY + (buttonHeight + spacing) * 4, buttonWidth, buttonHeight, BtnGaussianBlur_Click);
            CreateButton("中值滤波", 410, startY + (buttonHeight + spacing) * 5, buttonWidth, buttonHeight, BtnMedianBlur_Click);

            // 第五列按钮
            CreateButton("双边滤波", 540, startY, buttonWidth, buttonHeight, BtnBilateralFilter_Click);
            CreateButton("腐蚀操作", 540, startY + buttonHeight + spacing, buttonWidth, buttonHeight, BtnErode_Click);
            CreateButton("膨胀操作", 540, startY + (buttonHeight + spacing) * 2, buttonWidth, buttonHeight, BtnDilate_Click);
            CreateButton("开运算", 540, startY + (buttonHeight + spacing) * 3, buttonWidth, buttonHeight, BtnMorphOpen_Click);
            CreateButton("闭运算", 540, startY + (buttonHeight + spacing) * 4, buttonWidth, buttonHeight, BtnMorphClose_Click);
            CreateButton("形态学梯度", 540, startY + (buttonHeight + spacing) * 5, buttonWidth, buttonHeight, BtnMorphGradient_Click);

            // 第六列按钮
            CreateButton("绘制几何", 670, startY, buttonWidth, buttonHeight, BtnDrawShapes_Click);
            CreateButton("灰度转换", 670, startY + buttonHeight + spacing, buttonWidth, buttonHeight, BtnGray_Click);
            CreateButton("边缘检测", 670, startY + (buttonHeight + spacing) * 2, buttonWidth, buttonHeight, BtnEdge_Click);
            CreateButton("保存结果", 670, startY + (buttonHeight + spacing) * 3, buttonWidth, buttonHeight, BtnSave_Click);
        }

        private void CreateButton(string text, int x, int y, int width, int height, EventHandler handler)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Location = new System.Drawing.Point(x, y);
            btn.Size = new System.Drawing.Size(width, height);
            btn.Click += handler;
            this.Controls.Add(btn);
            operationButtons.Add(btn);
        }

        // 初始图片加载
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using (var openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "图像文件|*.jpg;*.png;*.bmp";
                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        currentImage?.Dispose();
                        currentImage = Cv2.ImRead(openDialog.FileName, ImreadModes.Color);
                        DisplayImage(originImageBox, currentImage);
                        proceedImageBox.Image = null;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"图片加载失败：{ex.Message}");
                    }
                }
            }
        }

        // 加载第二张图片
        private void BtnLoadSecond_Click(object sender, EventArgs e)
        {
            using (var openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "图像文件|*.jpg;*.png;*.bmp";
                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        secondImage?.Dispose();
                        secondImage = Cv2.ImRead(openDialog.FileName, ImreadModes.Color);
                        MessageBox.Show("第二张图片加载成功！");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"图片加载失败：{ex.Message}");
                    }
                }
            }
        }

        // 像素操作
        private void BtnPixelOperation_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = currentImage.Clone())
            {
                // 获取像素值 (BGR 格式)
                Vec3b pixelValue = result.At<Vec3b>(100, 100);
                MessageBox.Show($"像素值(BGR): {pixelValue.Item0}, {pixelValue.Item1}, {pixelValue.Item2}");

                // 修改像素值
                result.Set<Vec3b>(100, 100, new Vec3b(0, 0, 0)); // 设置为黑色

                DisplayImage(proceedImageBox, result);
            }
        }

        // ROI操作
        private void BtnRoiOperation_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = currentImage.Clone())
            {
                // 获取 ROI
                Rect roi = new Rect(50, 50, 100, 100);
                Mat roiMat = new Mat(result, roi);

                // 修改 ROI
                roiMat.SetTo(new Scalar(0, 255, 0)); // 设置为绿色

                DisplayImage(proceedImageBox, result);
            }
        }

        // 通道操作
        private void BtnChannelOperation_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = currentImage.Clone())
            {
                // 分离通道
                Mat[] channels = Cv2.Split(result);

                // 合并通道
                Cv2.Merge(channels, result);

                DisplayImage(proceedImageBox, result);

                // 释放通道资源
                foreach (var channel in channels)
                {
                    channel.Dispose();
                }
            }
        }

        // 图像缩放
        private void BtnResize_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                Cv2.Resize(currentImage, result, new OpenCvSharp.Size(200, 200));
                DisplayImage(proceedImageBox, result);
            }
        }

        // 图像旋转
        private void BtnRotate_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 计算旋转中心
                Point2f center = new Point2f(currentImage.Width / 2, currentImage.Height / 2);

                // 创建旋转矩阵
                Mat rotationMatrix = Cv2.GetRotationMatrix2D(center, 45, 1.0);

                // 应用旋转
                Cv2.WarpAffine(currentImage, result, rotationMatrix, currentImage.Size());

                DisplayImage(proceedImageBox, result);
            }
        }

        // 图像平移
        private void BtnTranslate_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 创建平移矩阵
                float[] data = { 1, 0, 50, 0, 1, 50 };
                Mat translationMatrix = new Mat(2, 3, MatType.CV_32F);
                Marshal.Copy(data, 0, translationMatrix.Data, data.Length);
                //Mat translationMatrix = new Mat(2, 3, MatType.CV_32FC1, new float[] { 1, 0, 50, 0, 1, 50 });

                // 应用平移
                Cv2.WarpAffine(currentImage, result, translationMatrix, currentImage.Size());

                DisplayImage(proceedImageBox, result);
            }
        }

        // 图像翻转
        private void BtnFlip_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 0: 垂直翻转, 1: 水平翻转, -1: 双向翻转
                Cv2.Flip(currentImage, result, FlipMode.Y);

                DisplayImage(proceedImageBox, result);
            }
        }

        // 图像加法
        private void BtnAddImages_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty() || secondImage == null || secondImage.Empty())
            {
                MessageBox.Show("请先加载两张图像");
                return;
            }

            // 确保两张图像尺寸相同
            if (currentImage.Size() != secondImage.Size())
            {
                Cv2.Resize(secondImage, secondImage, currentImage.Size());
            }

            using (Mat result = new Mat())
            {
                Cv2.Add(currentImage, secondImage, result);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 图像减法
        private void BtnSubtractImages_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty() || secondImage == null || secondImage.Empty())
            {
                MessageBox.Show("请先加载两张图像");
                return;
            }

            // 确保两张图像尺寸相同
            if (currentImage.Size() != secondImage.Size())
            {
                Cv2.Resize(secondImage, secondImage, currentImage.Size());
            }

            using (Mat result = new Mat())
            {
                Cv2.Subtract(currentImage, secondImage, result);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 图像混合
        private void BtnBlendImages_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty() || secondImage == null || secondImage.Empty())
            {
                MessageBox.Show("请先加载两张图像");
                return;
            }

            // 确保两张图像尺寸相同
            if (currentImage.Size() != secondImage.Size())
            {
                Cv2.Resize(secondImage, secondImage, currentImage.Size());
            }

            using (Mat result = new Mat())
            {
                // 混合参数：第一张权重0.7，第二张权重0.3，亮度调整10
                Cv2.AddWeighted(currentImage, 0.7, secondImage, 0.3, 10, result);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 图像乘法
        private void BtnMultiplyImages_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty() || secondImage == null || secondImage.Empty())
            {
                MessageBox.Show("请先加载两张图像");
                return;
            }

            // 确保两张图像尺寸相同
            if (currentImage.Size() != secondImage.Size())
            {
                Cv2.Resize(secondImage, secondImage, currentImage.Size());
            }

            using (Mat result = new Mat())
            {
                Cv2.Multiply(currentImage, secondImage, result);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 图像除法
        private void BtnDivideImages_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty() || secondImage == null || secondImage.Empty())
            {
                MessageBox.Show("请先加载两张图像");
                return;
            }

            // 确保两张图像尺寸相同
            if (currentImage.Size() != secondImage.Size())
            {
                Cv2.Resize(secondImage, secondImage, currentImage.Size());
            }

            using (Mat result = new Mat())
            {
                Cv2.Divide(currentImage, secondImage, result);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 位与运算
        private void BtnBitwiseAnd_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty() || secondImage == null || secondImage.Empty())
            {
                MessageBox.Show("请先加载两张图像");
                return;
            }

            // 确保两张图像尺寸相同
            if (currentImage.Size() != secondImage.Size())
            {
                Cv2.Resize(secondImage, secondImage, currentImage.Size());
            }

            using (Mat result = new Mat())
            {
                Cv2.BitwiseAnd(currentImage, secondImage, result);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 位或运算
        private void BtnBitwiseOr_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty() || secondImage == null || secondImage.Empty())
            {
                MessageBox.Show("请先加载两张图像");
                return;
            }

            // 确保两张图像尺寸相同
            if (currentImage.Size() != secondImage.Size())
            {
                Cv2.Resize(secondImage, secondImage, currentImage.Size());
            }

            using (Mat result = new Mat())
            {
                Cv2.BitwiseOr(currentImage, secondImage, result);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 位非运算
        private void BtnBitwiseNot_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                Cv2.BitwiseNot(currentImage, result);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 位异或运算
        private void BtnBitwiseXor_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty() || secondImage == null || secondImage.Empty())
            {
                MessageBox.Show("请先加载两张图像");
                return;
            }

            // 确保两张图像尺寸相同
            if (currentImage.Size() != secondImage.Size())
            {
                Cv2.Resize(secondImage, secondImage, currentImage.Size());
            }

            using (Mat result = new Mat())
            {
                Cv2.BitwiseXor(currentImage, secondImage, result);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 简单阈值处理
        private void BtnThreshold_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat gray = new Mat())
            using (Mat result = new Mat())
            {
                // 转换为灰度图
                Cv2.CvtColor(currentImage, gray, ColorConversionCodes.BGR2GRAY);

                // 应用阈值
                Cv2.Threshold(gray, result, 127, 255, ThresholdTypes.Binary);

                DisplayImage(proceedImageBox, result);
            }
        }

        // 自适应阈值处理
        private void BtnAdaptiveThreshold_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat gray = new Mat())
            using (Mat result = new Mat())
            {
                // 转换为灰度图
                Cv2.CvtColor(currentImage, gray, ColorConversionCodes.BGR2GRAY);

                // 自适应阈值处理
                Cv2.AdaptiveThreshold(
                    gray,
                    result,
                    255,
                    AdaptiveThresholdTypes.MeanC,
                    ThresholdTypes.Binary,
                    11,
                    2
                );

                DisplayImage(proceedImageBox, result);
            }
        }

        // Otsu二值化
        private void BtnOtsuThreshold_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat gray = new Mat())
            using (Mat result = new Mat())
            {
                // 转换为灰度图
                Cv2.CvtColor(currentImage, gray, ColorConversionCodes.BGR2GRAY);

                // Otsu二值化
                Cv2.Threshold(gray, result, 0, 255, ThresholdTypes.Binary | ThresholdTypes.Otsu);

                DisplayImage(proceedImageBox, result);
            }
        }

        // 均值滤波
        private void BtnMeanBlur_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 应用均值滤波
                Cv2.Blur(currentImage, result, new OpenCvSharp.Size(5, 5));
                DisplayImage(proceedImageBox, result);
            }
        }

        // 高斯滤波
        private void BtnGaussianBlur_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 应用高斯滤波
                Cv2.GaussianBlur(currentImage, result, new OpenCvSharp.Size(5, 5), 0);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 中值滤波
        private void BtnMedianBlur_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 应用中值滤波
                Cv2.MedianBlur(currentImage, result, 5);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 双边滤波
        private void BtnBilateralFilter_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 应用双边滤波
                Cv2.BilateralFilter(currentImage, result, 9, 75, 75);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 腐蚀操作
        private void BtnErode_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 定义结构元素
                Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));

                // 腐蚀操作
                Cv2.Erode(currentImage, result, kernel);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 膨胀操作
        private void BtnDilate_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 定义结构元素
                Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));

                // 膨胀操作
                Cv2.Dilate(currentImage, result, kernel);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 开运算
        private void BtnMorphOpen_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 定义结构元素
                Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));

                // 开运算（先腐蚀后膨胀）
                Cv2.MorphologyEx(currentImage, result, MorphTypes.Open, kernel);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 闭运算
        private void BtnMorphClose_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 定义结构元素
                Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));

                // 闭运算（先膨胀后腐蚀）
                Cv2.MorphologyEx(currentImage, result, MorphTypes.Close, kernel);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 形态学梯度
        private void BtnMorphGradient_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat result = new Mat())
            {
                // 定义结构元素
                Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));

                // 形态学梯度（膨胀图减腐蚀图）
                Cv2.MorphologyEx(currentImage, result, MorphTypes.Gradient, kernel);
                DisplayImage(proceedImageBox, result);
            }
        }

        // 绘制几何图形
        private void BtnDrawShapes_Click(object sender, EventArgs e)
        {
            // 创建空白图像
            using (Mat result = new Mat(new OpenCvSharp.Size(800, 500), MatType.CV_8UC3, new Scalar(255, 255, 255)))
            {
                // 绘制矩形
                Cv2.Rectangle(result, new Rect(50, 50, 150, 150), Scalar.Red, 2);

                // 绘制圆形
                Cv2.Circle(result, new OpenCvSharp.Point(400, 150), 80, Scalar.Green, -1);

                // 绘制直线
                Cv2.Line(result, new OpenCvSharp.Point(600, 50), new OpenCvSharp.Point(750, 180), Scalar.Blue, 3);

                // 绘制椭圆
                Cv2.Ellipse(result, new RotatedRect(new Point2f(200, 300), new Size2f(150, 80), 0), Scalar.Green, 2);

                // 绘制多边形
                OpenCvSharp.Point[] points = {
                    new OpenCvSharp.Point(200, 100),
                    new OpenCvSharp.Point(100, 200),
                    new OpenCvSharp.Point(150, 350),
                    new OpenCvSharp.Point(250, 350),
                    new OpenCvSharp.Point(300, 200)
                };
                Cv2.Polylines(result, new[] { points }, true, Scalar.Blue, 2);

                DisplayImage(proceedImageBox, result);
            }
        }

        // 灰度转换
        private void BtnGray_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat grayImage = new Mat())
            {
                Cv2.CvtColor(currentImage, grayImage, ColorConversionCodes.BGR2GRAY);
                DisplayImage(proceedImageBox, grayImage);
            }
        }

        // 边缘检测
        private void BtnEdge_Click(object sender, EventArgs e)
        {
            if (currentImage == null || currentImage.Empty())
            {
                MessageBox.Show("请先加载图像");
                return;
            }

            using (Mat grayImage = new Mat())
            using (Mat edges = new Mat())
            {
                Cv2.CvtColor(currentImage, grayImage, ColorConversionCodes.BGR2GRAY);
                Cv2.Canny(grayImage, edges, 50, 150);
                DisplayImage(proceedImageBox, edges);
            }
        }

        // 保存结果
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (proceedImageBox.Image == null)
            {
                MessageBox.Show("没有可保存的图像");
                return;
            }

            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PNG图像|*.png|JPEG图像|*.jpg|位图文件|*.bmp";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        proceedImageBox.Image.Save(saveDialog.FileName);
                        MessageBox.Show($"图像已保存到: {saveDialog.FileName}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"保存失败: {ex.Message}");
                    }
                }
            }
        }

        // 显示图像
        private void DisplayImage(PictureBox pictureBox, Mat image)
        {
            if (image == null || image.Empty())
            {
                return;
            }

            try
            {
                // 释放旧图像资源
                if (pictureBox.Image != null)
                {
                    var oldImage = pictureBox.Image;
                    pictureBox.Image = null;
                    oldImage.Dispose();
                }

                // 自适应显示
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox.Image = image.ToBitmap();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"显示图像错误：{ex.Message}");
            }
        }

        // 窗体关闭时释放资源
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            currentImage?.Dispose();
            secondImage?.Dispose();

            // 释放PictureBox中的图像资源
            if (originImageBox.Image != null)
            {
                originImageBox.Image.Dispose();
                originImageBox.Image = null;
            }

            if (proceedImageBox.Image != null)
            {
                proceedImageBox.Image.Dispose();
                proceedImageBox.Image = null;
            }
        }
    }
}