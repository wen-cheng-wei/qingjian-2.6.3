using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;
partial class Note{
 ToolTip tips=new ToolTip();static Color ink=Color.FromArgb(36,36,40),blue=Color.FromArgb(0,101,211),chrome=Color.FromArgb(248,248,250),line=Color.FromArgb(229,229,234);
 class SoftButton:Button{
 public Color dot;bool hover;
 protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}
 protected override void OnMouseLeave(EventArgs e){hover=false;Invalidate();base.OnMouseLeave(e);}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(Parent.BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;bool active=Text=="已置顶";if(!dot.IsEmpty){using(var b=new SolidBrush(dot))g.FillEllipse(b,(Width-13)/2,(Height-13)/2,13,13);if(!hover)return;}
 else if(hover||active||Text=="＋ 新建"){using(var p=new GraphicsPath()){int y=(Height-30)/2;p.AddArc(1,y,16,16,180,90);p.AddArc(Width-18,y,16,16,270,90);p.AddArc(Width-18,y+14,16,16,0,90);p.AddArc(1,y+14,16,16,90,90);p.CloseFigure();using(var b=new SolidBrush(hover?Color.FromArgb(220,231,246):Color.FromArgb(228,239,255)))g.FillPath(b,p);}}
 TextRenderer.DrawText(g,Text,Font,ClientRectangle,dot.IsEmpty?ForeColor:ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);}
 }
 void Light(int x,string glyph,Color c,string tip,Action a){var b=(SoftButton)Add(head,glyph,x,21,a);b.dot=c;b.Font=new Font("Segoe UI",8);tips.SetToolTip(b,tip);}
 void Max(){MaximizedBounds=Screen.FromControl(this).WorkingArea;WindowState=WindowState==FormWindowState.Maximized?FormWindowState.Normal:FormWindowState.Maximized;}
 void Header(){Light(12,"×",Color.FromArgb(255,95,87),"关闭",Close);Light(33,"−",Color.FromArgb(255,189,46),"最小化",()=>WindowState=FormWindowState.Minimized);Light(54,"+",Color.FromArgb(40,201,64),"最大化 / 还原",Max);
 var title=new Label{Text="轻笺",Width=58,Height=50,TextAlign=ContentAlignment.MiddleCenter,Font=new Font(Font,FontStyle.Bold)};head.Controls.Add(title);head.Resize+=(o,e)=>title.Left=head.Width/2-29;title.Left=head.Width/2-29;
 MouseEventHandler drag=(s,e)=>{if(e.Button!=MouseButtons.Left)return;if(e.Clicks==2){Max();return;}ReleaseCapture();SendMessage(Handle,161,2,0);};head.MouseDown+=drag;title.MouseDown+=drag;
 pin=Add(head,"置顶",-152,62,()=>{TopMost=!TopMost;Pin();});pin.ForeColor=blue;tips.SetToolTip(pin,"置顶时保持在普通窗口上方，暂停自动收起");Pin();Add(head,"＋ 新建",-86,76,()=>{NameNote(true);}).ForeColor=blue;
 Add(foot,"全部便笺",10,84,MenuNotes).ForeColor=blue;
 info.SetBounds(foot.Width-187,0,169,42);info.Anchor=AnchorStyles.Right|AnchorStyles.Top;info.TextAlign=ContentAlignment.MiddleRight;info.Font=new Font(Font.FontFamily,9);foot.Controls.Add(info);foot.Paint+=(o,e)=>{using(var p=new Pen(line))e.Graphics.DrawLine(p,0,0,foot.Width,0);};}
 void StyleNote(){ForeColor=edit.ForeColor=ink;head.BackColor=foot.BackColor=chrome;BackColor=edit.BackColor=new[]{Color.FromArgb(255,253,246),Color.FromArgb(242,251,246),Color.FromArgb(244,248,255),Color.FromArgb(251,246,255)}[theme];}
 class Strip:ToolStripProfessionalRenderer{protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e){if(e.ToolStrip is MenuStrip){using(var pen=new Pen(line))e.Graphics.DrawLine(pen,0,e.ToolStrip.Height-1,e.ToolStrip.Width, e.ToolStrip.Height-1);}else base.OnRenderToolStripBorder(e);}}
 void StyleMenu(){bar.Renderer=new Strip();bar.BackColor=chrome;bar.ForeColor=ink;bar.Padding=new Padding(10,1,0,7);foreach(ToolStripMenuItem i in bar.Items){i.Padding=new Padding(4,3,4,3);if(i.Text.Contains("(&"))i.Text=i.Text.Split('(')[0];}}
}



