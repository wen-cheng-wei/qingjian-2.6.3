using System;using System.Collections.Generic;using System.ComponentModel;using System.Drawing;using System.IO;using System.Linq;using System.Net;using System.Text;using System.Text.RegularExpressions;using System.Windows.Forms;
partial class Note{
 const string ToolUA="Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36 Edg/141.0.0.0";
 static Form toolboxForm,translatorForm;
 void ToolsMenu(){
  var tools=bar.Items.OfType<ToolStripMenuItem>().FirstOrDefault(x=>x.Text.StartsWith("工具箱"));
  if(tools==null){tools=new ToolStripMenuItem("工具箱(&T)");int at=bar.Items.Count;for(int i=0;i<bar.Items.Count;i++)if(bar.Items[i].Text.StartsWith("帮助")){at=i;break;}bar.Items.Insert(at,tools);}
  Cmd(tools,"中英文互译…",Keys.None,OpenTranslator);
  Cmd(tools,"工具箱…",Keys.None,OpenToolbox);
 }
 void PlaceTool(Form f){var r=Screen.FromControl(this).WorkingArea;f.StartPosition=FormStartPosition.Manual;f.Location=new Point(Math.Max(r.Left,Math.Min(Left+36,r.Right-f.Width-12)),Math.Max(r.Top,Math.Min(Top+36,r.Bottom-f.Height-12)));}
 void OpenToolbox(){
  if(toolboxForm!=null&&!toolboxForm.IsDisposed){toolboxForm.Activate();return;}
  var d=toolboxForm=new Form{Text="轻笺 · 工具箱",ClientSize=new Size(392,196),BackColor=chrome,Font=Font,ForeColor=ink,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ShowInTaskbar=false};
  PlaceTool(d);
  d.Controls.Add(new Label{Text="小工具",Bounds=new Rectangle(18,14,300,28),Font=new Font(Font,FontStyle.Bold)});
  var card=new Panel{Bounds=new Rectangle(18,50,356,112),BackColor=Color.White};
  card.Controls.Add(new Label{Text="中英文互译",Bounds=new Rectangle(16,14,180,26),Font=new Font(Font,FontStyle.Bold),ForeColor=ink});
  card.Controls.Add(new Label{Text="输入中文或英文，自动识别并翻译成对应语言",Bounds=new Rectangle(16,44,214,50),ForeColor=Color.DimGray});
  var go=new Button{Text="打开",Bounds=new Rectangle(252,32,88,44),BackColor=blue,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
  go.FlatAppearance.BorderSize=0;go.Click+=(o,e)=>OpenTranslator();
  card.Controls.Add(go);d.Controls.Add(card);
  d.FormClosed+=(o,e)=>toolboxForm=null;
  d.Show(this);
 }
 void OpenTranslator(){
  if(translatorForm!=null&&!translatorForm.IsDisposed){translatorForm.Activate();return;}
  ServicePointManager.Expect100Continue=false;
  var d=translatorForm=new Form{Text="中英文互译 · 轻笺工具箱",ClientSize=new Size(560,438),BackColor=chrome,Font=Font,ForeColor=ink,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ShowInTaskbar=false};
  PlaceTool(d);
  var hint=new Label{Text="输入中文或英文，停顿片刻即自动翻译（中 ⇄ 英）",Bounds=new Rectangle(16,12,400,26),ForeColor=Color.DimGray};
  var dir=new Label{Text="等待输入",Bounds=new Rectangle(420,12,124,26),TextAlign=ContentAlignment.MiddleRight,ForeColor=blue};
  var src=new TextBox{Bounds=new Rectangle(16,44,528,152),Multiline=true,ScrollBars=ScrollBars.Vertical,AcceptsReturn=true,WordWrap=true,Font=new Font("Microsoft YaHei UI",11),BorderStyle=BorderStyle.FixedSingle};
  var dst=new TextBox{Bounds=new Rectangle(16,236,528,148),Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,WordWrap=true,BackColor=Color.White,Font=new Font("Microsoft YaHei UI",11),BorderStyle=BorderStyle.FixedSingle};
  d.Controls.AddRange(new Control[]{hint,dir,src,dst});
  var copy=new Button{Text="复制译文",Bounds=new Rectangle(16,396,100,34),FlatStyle=FlatStyle.Flat};
  var clear=new Button{Text="清空",Bounds=new Rectangle(124,396,80,34),FlatStyle=FlatStyle.Flat};
  var insert=new Button{Text="插入到便笺",Bounds=new Rectangle(212,396,104,34),FlatStyle=FlatStyle.Flat,ForeColor=blue};
  var close=new Button{Text="关闭",Bounds=new Rectangle(456,396,88,34),FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.OK};
  d.Controls.AddRange(new Control[]{copy,clear,insert,close});d.AcceptButton=close;
  var delay=new Timer{Interval=650};var worker=new BackgroundWorker{WorkerSupportsCancellation=true};bool busy=false;int seq=0;
  Action run=null;run=()=>{
   string text=src.Text.Trim();
   if(text.Length==0){dst.Text="";dir.Text="等待输入";return;}
   if(busy){delay.Stop();delay.Start();return;}
   if(text.Length>3000){dst.Text="文本过长，请分次翻译（单次最多 3000 字）。";dir.Text="超出长度";return;}
   bool zh=HasChinese(text);string from=zh?"zh-Hans":"en",to=zh?"en":"zh-Hans";
   busy=true;int id=++seq;dir.Text="正在翻译…";
   worker.RunWorkerAsync(new object[]{text,from,to,id});
  };
  worker.DoWork+=(o,e)=>{var a=(object[])e.Argument;string result=TranslateText((string)a[0],(string)a[1],(string)a[2]);e.Result=new object[]{a[3],result};};
  worker.RunWorkerCompleted+=(o,e)=>{busy=false;if(d.IsDisposed)return;var a=(object[])(e.Result??new object[]{seq,""});if((int)a[0]!=seq)return;if(e.Error!=null){dst.Text="翻译失败："+e.Error.Message;dir.Text="翻译失败";}else{dst.Text=(string)a[1];dir.Text=HasChinese(src.Text)?"中文 → 英文":"英文 → 中文";}};
  src.TextChanged+=(o,e)=>{delay.Stop();dir.Text=src.Text.Trim().Length==0?"等待输入":"输入中…";delay.Start();};
  delay.Tick+=(o,e)=>{delay.Stop();run();};
  copy.Click+=(o,e)=>{if(dst.Text.Length==0)return;try{Clipboard.SetText(dst.Text);dir.Text="已复制译文";}catch(Exception ex){MessageBox.Show(d,ex.Message,"复制失败");}};
  clear.Click+=(o,e)=>{src.Clear();dst.Clear();dir.Text="等待输入";src.Focus();};
  insert.Click+=(o,e)=>{if(dst.Text.Length==0)return;edit.SelectedText=dst.Text;d.Close();};
  d.FormClosed+=(o,e)=>{worker.CancelAsync();delay.Dispose();translatorForm=null;};
  d.Show(this);
 }
 static bool HasChinese(string s){return Regex.IsMatch(s,@"[\u3400-\u9fff\uf900-\ufaff]");}
 static string JsonQuote(string s){var b=new StringBuilder(s.Length+16);b.Append('"');foreach(char c in s){if(c=='"'||c=='\\')b.Append('\\').Append(c);else if(c=='\n')b.Append("\\n");else if(c=='\r')b.Append("\\r");else if(c=='\t')b.Append("\\t");else if(c<0x20)b.Append("\\u").Append(((int)c).ToString("x4"));else b.Append(c);}return b.Append('"').ToString();}
 static string UnescapeJson(string s){var b=new StringBuilder(s.Length);for(int i=0;i<s.Length;i++){if(s[i]!='\\'||i+1>=s.Length){b.Append(s[i]);continue;}char c=s[++i];if(c=='n')b.Append('\n');else if(c=='r')b.Append('\r');else if(c=='t')b.Append('\t');else if(c=='b')b.Append('\b');else if(c=='f')b.Append('\f');else if(c=='u'&&i+4<s.Length){string h=s.Substring(i+1,4);int code;if(int.TryParse(h,System.Globalization.NumberStyles.HexNumber,null,out code)){b.Append((char)code);i+=4;}else b.Append("\\u").Append(h);}else b.Append(c);}return b.ToString();}
 static string PickJsonString(string json,string key){var m=Regex.Match(json,"\""+Regex.Escape(key)+"\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"");return m.Success?UnescapeJson(m.Groups[1].Value):"";}
 static string PickGoogle(string json){var b=new StringBuilder();foreach(Match m in Regex.Matches(json,"\\[\"((?:\\\\.|[^\"\\\\])*)\",\""))b.Append(UnescapeJson(m.Groups[1].Value));if(b.Length==0){var m=Regex.Match(json,"\\[\\[\\[\"((?:\\\\.|[^\"\\\\])*)\"");if(m.Success)b.Append(UnescapeJson(m.Groups[1].Value));}return b.ToString();}
 static string HttpGet(string url){var req=(HttpWebRequest)WebRequest.Create(url);req.Method="GET";req.Timeout=10000;req.ReadWriteTimeout=10000;req.UserAgent=ToolUA;req.Accept="*/*";using(var r=(HttpWebResponse)req.GetResponse())using(var sr=new StreamReader(r.GetResponseStream(),Encoding.UTF8))return sr.ReadToEnd();}
 static string HttpPost(string url,string body){var req=(HttpWebRequest)WebRequest.Create(url);req.Method="POST";req.Timeout=10000;req.ReadWriteTimeout=10000;req.UserAgent=ToolUA;req.Accept="*/*";req.Headers["Accept-Language"]="zh-CN,zh;q=0.9,en;q=0.8";req.ContentType="application/json";var bytes=Encoding.UTF8.GetBytes(body);req.ContentLength=bytes.Length;using(var s=req.GetRequestStream())s.Write(bytes,0,bytes.Length);using(var r=(HttpWebResponse)req.GetResponse())using(var sr=new StreamReader(r.GetResponseStream(),Encoding.UTF8))return sr.ReadToEnd();}
 static List<string> Chunks(string text,int max){var list=new List<string>();var cur=new StringBuilder();foreach(string line in text.Replace("\r\n","\n").Replace("\r","\n").Split('\n')){string piece=line;while(piece.Length>max){if(cur.Length>0){list.Add(cur.ToString());cur.Clear();}list.Add(piece.Substring(0,max));piece=piece.Substring(max);}if(cur.Length+piece.Length+1>max&&cur.Length>0){list.Add(cur.ToString());cur.Clear();}cur.Append(piece).Append('\n');}if(cur.Length>0)list.Add(cur.ToString().TrimEnd('\n'));return list;}
 static string TranslateText(string text,string from,string to){
  string[] providers={"edge","google","mymemory"};
  foreach(string p in providers){
   try{
    int max=p=="edge"?900:(p=="google"?1500:450);
    var parts=Chunks(text,max);var sb=new StringBuilder();
    for(int i=0;i<parts.Count;i++){
     string single="";
     if(p=="edge"){
      string url="https://edge.microsoft.com/translate/translatetext?from="+from+"&to="+to;
      single=PickJsonString(HttpPost(url,"["+JsonQuote(parts[i])+"]"),"text");
     }else if(p=="google"){
      string sl=from.StartsWith("zh")?"zh-CN":"en",tl=to.StartsWith("zh")?"zh-CN":"en";
      string url="https://translate.googleapis.com/translate_a/single?client=gtx&sl="+sl+"&tl="+tl+"&dt=t&q="+Uri.EscapeDataString(parts[i]);
      single=PickGoogle(HttpGet(url));
     }else{
      string pair=(from.StartsWith("zh")?"zh-CN":"en")+"|"+(to.StartsWith("zh")?"zh-CN":"en");
      string url="https://api.mymemory.translated.net/get?q="+Uri.EscapeDataString(parts[i])+"&langpair="+Uri.EscapeDataString(pair);
      single=PickJsonString(HttpGet(url),"translatedText");
      if(single.Contains("MYMEMORY WARNING"))single="";
     }
     if(string.IsNullOrEmpty(single))throw new Exception("空译文");
     if(i>0&&sb.Length>0&&sb[sb.Length-1]!='\n')sb.Append('\n');
     sb.Append(single);
    }
    return sb.ToString();
   }catch{}
  }
  throw new Exception("翻译服务暂不可用，请检查网络连接后重试。");
 }
}
