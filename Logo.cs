using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
class Logo{
 static void Main(){
 using(var b=new Bitmap(64,64))using(var g=Graphics.FromImage(b)){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 var p=new GraphicsPath();
 for(int i=0;i<4;i++)p.AddArc(i==0||i==3?1:31,i<2?1:31,32,32,180+i*90,90);
 p.CloseFigure();
 using(var br=new LinearGradientBrush(new Point(8,4),new Point(54,63),Color.FromArgb(140,255,219),Color.FromArgb(90,144,255)))g.FillPath(br,p);
 g.TranslateTransform(32,32);g.RotateTransform(45);
 var dark=Color.FromArgb(18,24,47);
 using(var pen=new Pen(dark,5)){pen.StartCap=pen.EndCap=LineCap.Round;g.DrawLine(pen,-11,-6,11,-6);g.DrawLines(pen,new Point[]{new Point(-6,-5),new Point(-6,12),new Point(0,19),new Point(6,12),new Point(6,-5)});}
 using(var pen=new Pen(dark,14)){pen.StartCap=LineCap.Round;g.DrawLine(pen,0,-16,0,-6);}
 g.FillRectangle(Brushes.White,-3,3,6,9);
 b.Save("DotHue.png",System.Drawing.Imaging.ImageFormat.Png);
 var bytes=File.ReadAllBytes("DotHue.png");
 using(var w=new BinaryWriter(File.Create("Prism.ico"))){w.Write(new byte[]{0,0,1,0,1,0,64,64,0,0,1,0,32,0});w.Write(bytes.Length);w.Write(22);w.Write(bytes);}
 }}
}

