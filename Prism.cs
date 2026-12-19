using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.IO;
using System.Linq;
class Prism:Form {
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mods,int key);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("dwmapi.dll")] static extern int DwmFlush();
 [DllImport("user32.dll")] static extern bool ReleaseCapture();
 [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int m,int w,int l);
 [STAThread] static void Main(){SetProcessDPIAware();Application.EnableVisualStyles();Application.Run(new Prism());}
 static Color C(string s){return ColorTranslator.FromHtml("#"+s);}
 static string Hex(Color c){return "#"+c.R.ToString("X2")+c.G.ToString("X2")+c.B.ToString("X2");}
 static void Box(Graphics g,Color c,float x,float y,float w,float h,float r){
 using(var p=new GraphicsPath())using(var b=new SolidBrush(c)){
 float d=r*2;p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();g.FillPath(b,p);}}
 static void T(Graphics g,string s,float x,float y,float size,Color c,bool bold=false){
 using(var f=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
 using(var b=new SolidBrush(c))g.DrawString(s,f,b,x,y);}
 Color col=C("A99AFF"),mut=C("A5A6BB"),ink=C("15151F"),white=Color.White,card=C("262633"),mint=C("83F2CC");
 List<Color> history=new List<Color>();
 string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PrismPick","colors.txt");
 NotifyIcon tray; bool quick,freeze,busy,shot;string status="点击色值复制";int hover=-1;
 float scale;
 Prism(){
 Text="点色 · DotHue";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);DoubleBuffered=true;BackColor=ink;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.CenterScreen;
 using(var g=CreateGraphics())scale=Math.Min(g.DpiX/96f,(Screen.PrimaryScreen.WorkingArea.Height-24)/510f);
 ClientSize=new Size((int)(400*scale),(int)(510*scale));
 try{foreach(string s in File.ReadAllLines(path).Take(8))history.Add(ColorTranslator.FromHtml(s));if(history.Count>0)col=history[0];}catch{}
 var menu=new ContextMenuStrip();menu.Items.Add("打开点色",null,delegate{Restore();});menu.Items.Add("屏幕取色",null,delegate{Pick();});menu.Items.Add("区域截图",null,delegate{Pick(true);});menu.Items.Add("退出",null,delegate{Close();});
 tray=new NotifyIcon{Icon=Icon,Text=Text,Visible=true,ContextMenuStrip=menu};tray.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)Restore();};
 FormClosed+=delegate{tray.Dispose();};
 quick=RegisterHotKey(Handle,1,16384,119);freeze=RegisterHotKey(Handle,2,16387,67);shot=RegisterHotKey(Handle,3,16387,83);
 }
 void Restore(){if(busy)return;WindowState=FormWindowState.Normal;Show();BringToFront();Activate();}
 protected override void WndProc(ref Message m){if(m.Msg==786){if(!busy){if(m.WParam.ToInt32()==1)Instant();else Pick(m.WParam.ToInt32()==3);}return;}base.WndProc(ref m);}
 void Instant(){try{using(var b=new Bitmap(1,1)){using(var g=Graphics.FromImage(b))g.CopyFromScreen(Cursor.Position,Point.Empty,b.Size);SaveColor(b.GetPixel(0,0));}}catch{status="无法读取屏幕";Invalidate();}}
 void Pick(bool area=false){
 if(busy)return;busy=true;bool visible=Visible;Hide();
 try{DwmFlush();using(var f=new Lens(area)){if(f.ShowDialog()==DialogResult.OK){if(f.result==null)SaveColor(f.value);else{status=f.result;Invalidate();}visible=true;}}}
 catch(Exception e){MessageBox.Show(e.Message,"截屏失败");}finally{busy=false;if(visible)Restore();}}
 void Copy(string s){try{Clipboard.SetText(s);status="已复制 "+s;}catch{status="剪贴板忙，请重试";}Invalidate();}
 void SaveColor(Color c){col=c;history.RemoveAll(a=>a.ToArgb()==c.ToArgb());history.Insert(0,c);history=history.Take(8).ToList();Copy(Hex(c));
 try{Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllLines(path,history.Select(Hex));}catch{status="历史记录未保存";}}
 string RGB(){return string.Format("rgb({0}, {1}, {2})",col.R,col.G,col.B);}
 string HSL(){return string.Format("hsl({0}, {1}%, {2}%)",Math.Round(col.GetHue())%360,Math.Round(col.GetSaturation()*100),Math.Round(col.GetBrightness()*100));}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.ScaleTransform(scale,scale);g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 using(var logo=new Bitmap(System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("DotHue.png"))){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(logo,20,12,31,31);}T(g,"点色",57,15,18,white,true);T(g,"DOTHUE",107,20,12,mut,true);
 T(g,"−",316,11,24,hover==1?white:mut);T(g,"×",358,10,25,hover==2?Color.Salmon:mut);
 var fg=(col.R*299+col.G*587+col.B*114)>120000?ink:white;
 Box(g,col,20,56,360,145,18);T(g,"HEX",37,74,13,fg,true);T(g,Hex(col),32,109,45,fg,true);
 using(var pen=new Pen(fg,2)){g.DrawRectangle(pen,333,146,15,18);g.DrawLines(pen,new[]{new Point(339,142),new Point(339,139),new Point(355,139),new Point(355,158),new Point(352,158)});}
 for(int i=0;i<2;i++){int y=211+i*42;Box(g,hover==4+i?C("363648"):card,20,y,360,38,10);T(g,i==0?"RGB":"HSL",34,y+9,14,mut,true);T(g,i==0?RGB():HSL(),104,y+7,16,white);T(g,"复制",334,y+10,12,mut);}
 Box(g,hover==6?white:mint,20,307,175,64,14);
 Box(g,hover==16?white:C("BDB6FF"),205,307,175,64,14);
 for(int k=0;k<2;k++){
 int x=39+185*k;
 using(var pen=new Pen(ink,1.8f)){
 if(k==0){g.DrawEllipse(pen,x,328,20,20);g.DrawLine(pen,x-4,338,x+24,338);g.DrawLine(pen,x+10,324,x+10,352);}
 else{for(int i=0;i<4;i++){int u=x+(i%2)*21,v=328+(i/2)*20;g.DrawLines(pen,new[]{new Point(u+(i%2==0?7:-7),v),new Point(u,v),new Point(u,v+(i<2?7:-7))});}g.DrawRectangle(pen,x+6,334,9,8);}
 }
 T(g,k==0?"屏幕取色":"区域截图",x+37,315,17,ink,true);
 T(g,k==0?(freeze?"Ctrl + Alt + C":"快捷键占用"):(shot?"Ctrl + Alt + S":"快捷键占用"),x+37,341,12,ink);
 }
 T(g,"最近使用",20,385,14,white,true);T(g,quick?"F8  即时取色并复制":"F8 被占用",244,386,13,mut);
 for(int i=0;i<8;i++){int x=20+i*46;if(hover==7+i)Box(g,white,x-2,413,42,42,12);Box(g,i<history.Count?history[i]:card,x,415,38,38,10);}
 T(g,hover==16?"拖动框选，可取色、复制或保存 PNG":hover==6?"冻结桌面，单击像素复制 HEX":status,20,473,13,mint);Box(g,hover==1?C("414157"):card,285,466,95,31,9);T(g,"收起到托盘",297,472,13,hover==1?white:mut);
 }
 int Hit(int x,int y){if(y>=466&&y<497&&x>=285&&x<380)return 1;if(y<54)return x>347?2:x>300?1:0;if(x<20||x>=380)return -1;if(y>=56&&y<201)return 3;if(y>=211&&y<291)return y<251?4:5;if(y>=307&&y<371)return x<195?6:x>=205?16:-1;if(y>=415&&y<453&&(x-20)%46<38&&(x-20)/46<history.Count)return 7+(x-20)/46;return -1;}
 protected override void OnMouseMove(MouseEventArgs e){int i=Hit((int)(e.X/scale),(int)(e.Y/scale));if(i!=hover){hover=i;Cursor=i>0?Cursors.Hand:Cursors.Default;Invalidate();}}
 protected override void OnMouseDown(MouseEventArgs e){if(e.Button!=MouseButtons.Left)return;int i=Hit((int)(e.X/scale),(int)(e.Y/scale));switch(i){case 0:ReleaseCapture();SendMessage(Handle,161,2,0);break;case 1:hover=-1;Hide();break;case 2:Close();break;case 3:Copy(Hex(col));break;case 4:Copy(RGB());break;case 5:Copy(HSL());break;case 16:Pick(true);break;case 6:Pick();break;default:if(i>=7)SaveColor(history[i-7]);break;}}
 class Lens:Form{
 Bitmap bmp;Point p;public Color value;
 public Lens(bool region=false){area=region;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;Bounds=SystemInformation.VirtualScreen;TopMost=true;ShowInTaskbar=false;DoubleBuffered=true;Cursor=Cursors.Cross;
 bmp=new Bitmap(Width,Height);using(var g=Graphics.FromImage(bmp))g.CopyFromScreen(Location,Point.Empty,Size);p=PointToClient(Cursor.Position);screen=Screen.FromPoint(Cursor.Position).Bounds;screen.Offset(-Left,-Top);}
 protected override void Dispose(bool disposing){if(disposing&&bmp!=null)bmp.Dispose();base.Dispose(disposing);}
 Rectangle PanelAt(Point a){var r=Screen.FromPoint(PointToScreen(a)).Bounds;r.Offset(-Left,-Top);return new Rectangle(a.X+224>r.Right?a.X-220:a.X+20,a.Y+260>r.Bottom?a.Y-256:a.Y+20,200,236);}
 bool area,drag;Point start;Rectangle sel,screen,bar;public string result;
 void Finish(bool save){
 if(sel.Width<1||sel.Height<1)return;
 try{using(var crop=bmp.Clone(sel,System.Drawing.Imaging.PixelFormat.Format24bppRgb)){
 if(save){using(var d=new SaveFileDialog{Filter="PNG 图片|*.png",FileName="DotHue-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"}){
 if(d.ShowDialog(this)!=DialogResult.OK)return;crop.Save(d.FileName,System.Drawing.Imaging.ImageFormat.Png);result="截图已保存";}}
 else{Clipboard.SetImage(crop);result="截图已复制到剪贴板";}
 DialogResult=DialogResult.OK;}}
 catch(Exception ex){MessageBox.Show(this,ex.Message,"截图操作失败");}}
 void Back(){if(!area&&!sel.IsEmpty){area=true;Invalidate();}else DialogResult=DialogResult.Cancel;}
 void SelectTo(Point a){
 sel=Rectangle.Intersect(ClientRectangle,Rectangle.FromLTRB(Math.Min(start.X,a.X),Math.Min(start.Y,a.Y),Math.Max(start.X,a.X)+1,Math.Max(start.Y,a.Y)+1));Invalidate();}
 protected override void OnMouseMove(MouseEventArgs e){
 if(area){p=e.Location;if(drag)SelectTo(p);else Cursor=!sel.IsEmpty&&bar.Contains(p)?Cursors.Hand:Cursors.Cross;return;}
 Invalidate(PanelAt(p));p=e.Location;Invalidate(PanelAt(p));}
 protected override void OnMouseUp(MouseEventArgs e){if(drag){drag=false;Capture=false;SelectTo(e.Location);if(sel.Width<2||sel.Height<2)sel=Rectangle.Empty;}}
 protected override void OnMouseDown(MouseEventArgs e){
 if(e.Button!=MouseButtons.Left){Back();return;}
 if(area){
 if(!sel.IsEmpty&&bar.Contains(e.Location)){
 int n=(e.X-bar.X)/90;
 if(n==0){area=false;p=e.Location;Cursor=Cursors.Cross;Invalidate();}
 else if(n==1)Finish(false);else if(n==2)Finish(true);else DialogResult=DialogResult.Cancel;
 return;}
 screen=Screen.FromPoint(PointToScreen(e.Location)).Bounds;screen.Offset(-Left,-Top);
 start=e.Location;drag=true;Capture=true;SelectTo(start);return;}
 if(!sel.IsEmpty&&!sel.Contains(e.Location))return;value=bmp.GetPixel(e.X,e.Y);DialogResult=DialogResult.OK;}
 protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Escape){Back();return;}
 if(area){if(!drag&&!sel.IsEmpty){if(e.KeyCode==Keys.Enter||e.Control&&e.KeyCode==Keys.C)Finish(false);if(e.Control&&e.KeyCode==Keys.S)Finish(true);}return;}
 if(e.KeyCode==Keys.Enter){if(!sel.IsEmpty&&!sel.Contains(p))return;value=bmp.GetPixel(p.X,p.Y);DialogResult=DialogResult.OK;}
 var a=Cursor.Position;if(e.KeyCode==Keys.Left)a.X--;else if(e.KeyCode==Keys.Right)a.X++;else if(e.KeyCode==Keys.Up)a.Y--;else if(e.KeyCode==Keys.Down)a.Y++;else return;Cursor.Position=a;}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.DrawImageUnscaled(bmp,0,0);
 var dark=C("15151F");var green=C("83F2CC");int mid=screen.Left+screen.Width/2;
 if(area||!sel.IsEmpty){
 using(var shade=new SolidBrush(Color.FromArgb(125,9,11,22)))g.FillRectangle(shade,ClientRectangle);
 if(sel.IsEmpty){Box(g,dark,mid-190,screen.Top+32,380,46,12);T(g,"区域截图    拖动鼠标框选范围    Esc 取消",mid-166,screen.Top+44,16,green,true);return;}
 g.DrawImage(bmp,sel,sel,GraphicsUnit.Pixel);
 using(var pen=new Pen(green,2))g.DrawRectangle(pen,sel);
 if(area){int x=Math.Max(screen.Left,Math.Min(sel.Right-360,screen.Right-360));
 int y=sel.Bottom+54<screen.Bottom?sel.Bottom+8:Math.Max(screen.Top,sel.Top-54);
 bar=new Rectangle(x,y,360,46);
 Box(g,dark,x,y,360,46,10);
 if(drag)T(g,sel.Width+" × "+sel.Height+" px    松开预览截图",x+18,y+11,16,green);
 else{string[] labels={"取色","复制图片","保存 PNG","取消"};for(int i=0;i<4;i++)T(g,labels[i],x+90*i+12,y+12,15,i==1?green:Color.White,true);}
 return;}}
 Box(g,dark,mid-192,screen.Top+18,384,38,10);T(g,sel.IsEmpty?"屏幕取色    单击复制颜色    方向键微调    Esc 退出":"选区取色    在框内单击复制    Esc 或右键返回截图",mid-180,screen.Top+27,14,green,true);if(!sel.IsEmpty&&!sel.Contains(p))return;var r=PanelAt(p);g.TranslateTransform(r.X,r.Y);Box(g,C("15151F"),0,0,200,236,12);
 for(int i=-5;i<=5;i++)for(int j=-5;j<=5;j++){int x=p.X+i,y=p.Y+j;if(x>=0&&x<bmp.Width&&y>=0&&y<bmp.Height)using(var b=new SolidBrush(bmp.GetPixel(x,y)))g.FillRectangle(b,92+i*16,90+j*16,15,15);}
 g.DrawRectangle(Pens.Black,90,88,18,18);g.DrawRectangle(Pens.White,91,89,16,16);Color c=bmp.GetPixel(p.X,p.Y);Box(g,c,13,192,22,22,5);T(g,Hex(c),43,188,20,Color.White,true);T(g,sel.IsEmpty?"方向键微调    Enter 确认    Esc 取消":"方向键微调    Enter 确认    Esc 返回",9,215,11,Color.White);}
 }
}




