using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Runtime.InteropServices;
partial class Note:Form{
 readonly string dir;
 string path;
 bool dirty;
 int theme;
 ChineseEdit edit=new ChineseEdit();
 Panel head=new Panel(),foot=new Panel();
 Label info=new Label();
 Button pin;
 Timer timer=new Timer{Interval=600};
 Color[] colors={Color.FromArgb(255,246,205),Color.FromArgb(220,246,232),Color.FromArgb(224,237,255),Color.FromArgb(244,228,248)};
 [DllImport("user32.dll")]static extern bool ReleaseCapture();
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int msg,int wp,int lp);
 Button Add(Panel p,string text,int x,int width,Action click){
 var b=new SoftButton{Text=text,FlatStyle=FlatStyle.Flat,BackColor=Color.Transparent,Cursor=Cursors.Hand};
 b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(30,50,70,80);
 b.SetBounds(x<0?p.Width+x:x,3,width,p.Height-6);
 b.Anchor=AnchorStyles.Top|(x<0?AnchorStyles.Right:AnchorStyles.Left);
 b.Click+=(s,e)=>{try{click();}catch(Exception ex){MessageBox.Show(ex.Message,"轻笺");}};
 p.Controls.Add(b);return b;
 }
 string settings{get{return Path.Combine(dir,"window.ini");}}
 void PaintTheme(){StyleNote();}
 public Note(string folder,bool blank=false){
 dir=folder;Directory.CreateDirectory(dir);InitNotes();
 Text="轻笺";Font=new Font("Microsoft YaHei UI",10);ForeColor=Color.FromArgb(48,57,62);
 FormBorderStyle=FormBorderStyle.Sizable;ControlBox=false;Text="";ShowInTaskbar=true;
 MinimumSize=new Size(390,270);ClientSize=new Size(456,482);StartPosition=FormStartPosition.Manual;
 var screen=Screen.PrimaryScreen.WorkingArea;Location=new Point(screen.Right-Width-24,screen.Top+32);
 if(File.Exists(settings)){var a=File.ReadAllLines(settings);int n;if(a.Length>=7&&int.TryParse(a[4],out n)&&n>=0&&n<colors.Length){
 theme=n;TopMost=a[5]=="1";var r=new Rectangle(int.Parse(a[0]),int.Parse(a[1]),int.Parse(a[2]),int.Parse(a[3]));
 if(Screen.AllScreens.Any(s=>s.WorkingArea.Contains(new Point(r.X+60,r.Y+18))))Bounds=r;
 var last=Path.Combine(notes,Path.GetFileName(a[6]));if(File.Exists(last)&&last.EndsWith(".txt"))path=last;}}
 head.Dock=DockStyle.Top;head.Height=50;foot.Dock=DockStyle.Bottom;foot.Height=42;
 edit.Multiline=true;edit.ImeMode=ImeMode.NoControl;edit.DetectUrls=false;InitPaste();edit.BorderStyle=BorderStyle.None;edit.Dock=DockStyle.Fill;edit.Font=new Font("Microsoft YaHei UI",12);edit.ForeColor=ForeColor;edit.MaxLength=int.MaxValue;edit.ScrollBars=RichTextBoxScrollBars.Vertical;
 var body=new Panel{Dock=DockStyle.Fill,Padding=new Padding(23,20,6,12)};body.Controls.Add(edit);
 Controls.Add(body);Controls.Add(head);Controls.Add(foot);
 Header();
 PaintTheme();edit.TextChanged+=(s,e)=>{dirty=true;info.Text="未保存";timer.Stop();timer.Start();};
 FormClosing+=(s,e)=>{if(!Confirm()){e.Cancel=true;return;}try{var r=WindowState==FormWindowState.Normal?Bounds:RestoreBounds;File.WriteAllLines(settings,new[]{r.X+"",r.Y+"",r.Width+"",r.Height+"",theme+"",TopMost?"1":"0",Path.GetFileName(path)??""});}catch{}};
 BuildMenu();ExtraMenu();Writing();SetupPrefs();ToolsMenu();StyleMenu();Tasks();InitPet();InitEdge();KeyPreview=true;KeyDown+=(s,e)=>{if(e.Modifiers==Keys.Control&&e.KeyCode==Keys.S){Save();e.SuppressKeyPress=true;}if(e.Modifiers==Keys.Control&&e.KeyCode==Keys.N){NameNote(true);e.SuppressKeyPress=true;}};
 Multi();if(blank)Open(null);else Open(path??Directory.GetFiles(notes,"*.txt").OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault());Shown+=(s,e)=>edit.Focus();
 }
 void Pin(){pin.Text=TopMost?"已置顶":"置顶";}
 void Open(string file){pending=null;var text=file==null?"":File.ReadAllText(file);pictured=file!=null&&File.Exists(file+rich);if(pictured)edit.LoadFile(file+rich);else edit.Text=text;edit.ClearUndo();timer.Stop();dirty=false;path=file;Status();timer.Start();}
 void Status(){tips.SetToolTip(info,path??"新便笺");info.ForeColor=Color.FromArgb(107,109,117);info.Text=path==null?"随时记录":edit.TextLength+" 字  ·  已保存";}
 bool Save(){
 timer.Stop();if(!dirty)return true;
 try{
 
 string dest=path??Path.Combine(notes,(pending??DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff"))+".txt");if(path==null&&(File.Exists(dest)||File.Exists(dest+rich))){MessageBox.Show(this,"文件已存在，请按 F2 更名后保存。");return false;}
 WriteRich(dest);string tmp=dest+".tmp";File.WriteAllText(tmp,edit.Text);
 if(File.Exists(dest))File.Replace(tmp,dest,dest+".bak");else File.Move(tmp,dest);
 pending=null;path=dest;dirty=false;Status();return true;
 }catch{info.ForeColor=Color.Firebrick;info.Text="保存失败，请复制备份";return false;}
 }
 void MenuNotes(){Library(false);} [STAThread]static void Main(){Application.EnableVisualStyles();using(var mutex=new System.Threading.Mutex(true,"Local\\QingJianLiteNote",out created)){
 if(!created){MessageBox.Show("轻笺已运行，请从任务栏打开。");return;}
 try{RunNotes(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"QingJianLite"));}catch(Exception e){MessageBox.Show(e.Message,"轻笺");}}}
 static bool created;
}










