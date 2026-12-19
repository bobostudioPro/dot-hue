using System;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
class Check{
[STAThread]static void Main(){
Application.EnableVisualStyles();
using(var f=(Form)Activator.CreateInstance(typeof(Prism),true)){
using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,f.ClientRectangle);b.Save("ui.png");}
var z=BindingFlags.Instance|BindingFlags.NonPublic;
f.Show();Application.DoEvents();
Action<object,int,int> click=(obj,x,y)=>obj.GetType().GetMethod("OnMouseDown",z).Invoke(obj,new object[]{new MouseEventArgs(MouseButtons.Left,1,x,y,0)});
click(f,330*f.Width/400,480*f.Height/510);
if(f.Visible)throw new Exception("hide");
var tray=(NotifyIcon)f.GetType().GetField("tray",z).GetValue(f);
typeof(NotifyIcon).GetMethod("OnMouseClick",z).Invoke(tray,new object[]{new MouseEventArgs(MouseButtons.Left,1,0,0,0)});
if(!f.Visible)throw new Exception("restore");Console.WriteLine("tray OK");
var t=typeof(Prism).GetNestedType("Lens",BindingFlags.NonPublic);
using(var l=(Form)Activator.CreateInstance(t,new object[]{true})){
var flags=BindingFlags.Instance|BindingFlags.NonPublic;
foreach(string n in new[]{"OnMouseDown","OnMouseMove","OnMouseUp"})t.GetMethod(n,flags).Invoke(l,new object[]{new MouseEventArgs(MouseButtons.Left,1,n=="OnMouseDown"?100:419,n=="OnMouseDown"?100:299,0)});
var r=(Rectangle)t.GetField("sel",flags).GetValue(l);
using(var canvas=new Bitmap(l.Width,l.Height)){
l.DrawToBitmap(canvas,l.ClientRectangle);
var bar=(Rectangle)t.GetField("bar",flags).GetValue(l);
click(l,bar.X+28,bar.Y+22);
l.DrawToBitmap(canvas,l.ClientRectangle);
if(canvas.GetPixel(100,150).G!=242)throw new Exception("border");
click(l,50,50);if(l.DialogResult!=DialogResult.None)throw new Exception("outside");
t.GetMethod("OnKeyDown",flags).Invoke(l,new object[]{new KeyEventArgs(Keys.Escape)});
if(!(bool)t.GetField("area",flags).GetValue(l)||!r.Equals(t.GetField("sel",flags).GetValue(l)))throw new Exception("back");
click(l,bar.X+28,bar.Y+22);click(l,175,150);if(l.DialogResult!=DialogResult.OK)throw new Exception("inside");Console.WriteLine("selection OK");}
using(var crop=((Bitmap)t.GetField("bmp",flags).GetValue(l)).Clone(r,System.Drawing.Imaging.PixelFormat.Format24bppRgb)){Console.WriteLine(crop.Size);using(var m=new System.IO.MemoryStream()){crop.Save(m,System.Drawing.Imaging.ImageFormat.Png);Console.WriteLine(m.Length);}}
}
f.Close();}}}

