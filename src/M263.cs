using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
partial class Note{
 MenuStrip bar=new MenuStrip();string query="";float baseSize=12;int zoom=100;
 ToolStripMenuItem Group(string name){var g=new ToolStripMenuItem(name);bar.Items.Add(g);return g;}
 ToolStripMenuItem Cmd(ToolStripMenuItem g,string s,Keys k,Action f){var b=new ToolStripMenuItem(s){ShortcutKeys=k};b.Click+=(o,e)=>{try{f();}catch(Exception ex){MessageBox.Show(this,ex.Message,"轻笺");}};g.DropDownItems.Add(b);return b;}
 void BuildMenu(){bar.Font=new Font(Font.FontFamily,9);bar.BackColor=Color.White;bar.RenderMode=ToolStripRenderMode.System;bar.Padding=new Padding(0,2,0,2);Controls.Add(bar);bar.BringToFront();foreach(Control c in Controls)if(c.Dock==DockStyle.Fill){c.BringToFront();break;}MainMenuStrip=bar;
 const Keys C=Keys.Control;var g=Group("文件(&F)");Cmd(g,"新建",C|Keys.N,()=>{NameNote(true);});Cmd(g,"重命名…",Keys.F2,()=>NameNote(false));Cmd(g,"打开 TXT / MD（导入副本）…",C|Keys.O,Import);Cmd(g,"保存",C|Keys.S,()=>Save());Cmd(g,"另存为…",C|Keys.Shift|Keys.S,Export);g.DropDownItems.Add("-");Cmd(g,"打印…",C|Keys.P,PrintNote);Cmd(g,"退出",Keys.Alt|Keys.F4,Close);
 g=Group("编辑(&E)");Cmd(g,"撤销",C|Keys.Z,edit.Undo);g.DropDownItems.Add("-");Cmd(g,"剪切",C|Keys.X,edit.Cut);Cmd(g,"复制",C|Keys.C,edit.Copy);Cmd(g,"粘贴",C|Keys.V,PasteNote);Cmd(g,"删除",Keys.None,()=>edit.SelectedText="");g.DropDownItems.Add("-");Cmd(g,"查找…",C|Keys.F,()=>FindBox(false));Cmd(g,"查找下一个",Keys.F3,()=>{if(query.Length==0)FindBox(false);else FindNext();});Cmd(g,"替换…",C|Keys.H,()=>FindBox(true));Cmd(g,"转到行…",C|Keys.G,GoLine);Cmd(g,"全选",C|Keys.A,edit.SelectAll);Cmd(g,"时间和日期",Keys.F5,()=>edit.SelectedText=DateTime.Now.ToString("HH:mm yyyy-MM-dd"));
 g=Group("格式(&O)");var wrap=Cmd(g,"自动换行",Keys.None,()=>{int pos=edit.SelectionStart;edit.WordWrap=!edit.WordWrap;edit.ScrollBars=edit.WordWrap?RichTextBoxScrollBars.Vertical:RichTextBoxScrollBars.Both;edit.SelectionStart=pos;});wrap.Checked=edit.WordWrap;wrap.CheckOnClick=true;Cmd(g,"字体…",Keys.None,()=>{using(var d=new FontDialog{Font=edit.Font,MaxSize=72,MinSize=6})if(d.ShowDialog(this)==DialogResult.OK){edit.Font=d.Font;baseSize=d.Font.Size;zoom=100;}});
 g=Group("查看(&V)");Cmd(g,"放大",C|Keys.Oemplus,()=>Zoom(zoom+10));Cmd(g,"缩小",C|Keys.OemMinus,()=>Zoom(zoom-10));Cmd(g,"恢复默认缩放",C|Keys.D0,()=>Zoom(100));var status=Cmd(g,"显示底栏",Keys.None,()=>foot.Visible=!foot.Visible);status.Checked=status.CheckOnClick=true;
 g=Group("工具箱(&T)");Cmd(g,"中英文互译",Keys.Control|Keys.Shift|Keys.T,TranslateWindow);g=Group("帮助(&H)");Cmd(g,"使用说明",Keys.F1,()=>MessageBox.Show(this,"关闭或切换时询问是否保存，Ctrl+S 手动保存。\n打开外部文件会导入副本，不会改写原件。\n另存为只导出当前内容，之后仍编辑本地便笺。\n通过底栏的「全部便笺」切换或查看文件夹。\n字体、换行和缩放仅本次运行有效。","轻笺 · 使用说明"));Cmd(g,"关于轻笺",Keys.None,()=>MessageBox.Show(this,"轻笺 "+version+"  ·  本地纯文本便笺\n"+notes,"关于"));}
 void Import(){using(var d=new OpenFileDialog{Filter="文本文件|*.txt;*.md;*.markdown;*.log"})if(d.ShowDialog(this)==DialogResult.OK)ReadCopy(d.FileName,false);} void Export(){using(var d=new SaveFileDialog{Filter="图文便笺|*.rtf|纯文字（不含图片）|*.txt",FilterIndex=pictured?1:2,DefaultExt=pictured?"rtf":"txt",FileName="便笺",OverwritePrompt=true})if(d.ShowDialog(this)==DialogResult.OK){if(d.FilterIndex==1)edit.SaveFile(d.FileName);else File.WriteAllText(d.FileName,edit.Text,System.Text.Encoding.UTF8);}}
 void Zoom(int n){zoom=Math.Max(50,Math.Min(n,300));edit.Font=new Font(edit.Font.FontFamily,baseSize*zoom/100,edit.Font.Style);}
 bool FindNext(){if(query.Length==0)return false;int i=edit.Text.IndexOf(query,edit.SelectionStart+edit.SelectionLength,StringComparison.OrdinalIgnoreCase);if(i<0)i=edit.Text.IndexOf(query,StringComparison.OrdinalIgnoreCase);if(i<0){MessageBox.Show(ActiveForm,"未找到匹配内容。");return false;}edit.Select(i,query.Length);edit.ScrollToCaret();return true;}
 void FindBox(bool replace){using(var d=new Form{Text=replace?"替换":"查找",Font=Font,ClientSize=new Size(352,replace?150:105),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,StartPosition=FormStartPosition.CenterParent}){
 var a=new TextBox{Text=edit.SelectionLength>0?edit.SelectedText:query,Left=80,Top=12,Width=254};var b=new TextBox{Left=80,Top=52,Width=254,Visible=replace};d.Controls.AddRange(new Control[]{a,b,new Label{Text="查找",Left=12,Top=15,Width=65},new Label{Text="替换为",Left=12,Top=55,Width=65,Visible=replace}});edit.HideSelection=false;
 for(int i=0;i<(replace?3:1);i++){int j=i;var btn=new Button{Text=new[]{"查找下一个","替换","全部替换"}[i],Left=10+i*112,Top=d.ClientSize.Height-47,Width=107,Height=34};d.Controls.Add(btn);if(i==0)d.AcceptButton=btn;btn.Click+=(o,e)=>{query=a.Text;if(query.Length==0)return;if(j==2){var re=new System.Text.RegularExpressions.Regex(System.Text.RegularExpressions.Regex.Escape(query),System.Text.RegularExpressions.RegexOptions.IgnoreCase);var matches=re.Matches(edit.Text);for(int k=matches.Count-1;k>=0;k--){edit.Select(matches[k].Index,matches[k].Length);edit.SelectedText=b.Text;}d.Close();return;}if(j==1&&string.Equals(edit.SelectedText,query,StringComparison.OrdinalIgnoreCase))edit.SelectedText=b.Text;FindNext();};}d.ShowDialog(this);edit.HideSelection=true;}}
 void GoLine(){string[] lines=edit.Text.Split('\n');using(var d=new Form{Text="转到行（1–"+lines.Length+"）",ClientSize=new Size(250,75),StartPosition=FormStartPosition.CenterParent,Font=Font,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){var n=new NumericUpDown{Minimum=1,Maximum=lines.Length,Left=12,Top=20};var ok=new Button{Text="转到",Left=150,Top=17,Height=34,DialogResult=DialogResult.OK};d.Controls.Add(n);d.Controls.Add(ok);d.AcceptButton=ok;if(d.ShowDialog(this)==DialogResult.OK){int p=0;for(int i=1;i<n.Value;i++)p+=lines[i-1].Length+1;edit.Select(p,0);edit.ScrollToCaret();}}}
 void PrintNote(){using(var doc=new PrintDocument())using(var dlg=new PrintDialog{Document=doc,UseEXDialog=true}){string s=edit.Text;doc.PrintPage+=(o,e)=>{int n,l;e.Graphics.MeasureString(s,edit.Font,e.MarginBounds.Size,StringFormat.GenericTypographic,out n,out l);if(n==0)return;e.Graphics.DrawString(s.Substring(0,n),edit.Font,Brushes.Black,e.MarginBounds,StringFormat.GenericTypographic);s=s.Substring(n);e.HasMorePages=s.Length>0;};if(dlg.ShowDialog(this)==DialogResult.OK)doc.Print();}}
}










