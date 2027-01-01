using System.IO;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

partial class Fishing
{
    [DllImport(X)] static extern IntPtr XCreateSimpleWindow(IntPtr d,IntPtr parent,int x,int y,uint width,uint height,uint border,UIntPtr edge,UIntPtr bg);
    [DllImport(X)] static extern int XSetClassHint(IntPtr d,IntPtr w,ref ClassHint hint);
    [DllImport(X)] static extern int XMapWindow(IntPtr d,IntPtr w);
    [DllImport(X)] static extern int XSetInputFocus(IntPtr d,IntPtr w,int revert,UIntPtr time);
    static void CheckX(bool ok,string label) { if (!ok) throw new Exception(label); Console.WriteLine(label+" OK"); }
    [STAThread]
    public static void Smoke()
    {
        if(Environment.GetEnvironmentVariable("FISHING_TEST_XVFB")!="1") throw new Exception("Xvfb only");
        CheckX(OpenDesktop(),"XTEST");
        Application.EnableVisualStyles();
        using(var f=new Fishing())
        {
            f.Show();
            Application.DoEvents();
            f.timer.Stop();
            using(var bmp=new Bitmap(f.Width,f.Height)) {
                f.DrawToBitmap(bmp,f.ClientRectangle);
                f.english=!f.english;
                f.DrawToBitmap(bmp,f.ClientRectangle);
            }
            f.Store();
            CheckX(File.Exists(f.prefs),"UI preferences");
            var root=XDefaultRootWindow(display);
            var w=XCreateSimpleWindow(display,root,32,40,1280,720,0,UIntPtr.Zero,(UIntPtr)0x33aa55u);
            XMapWindow(display,w);
            XSetInputFocus(display,w,1,UIntPtr.Zero);
            XSync(display,0);
            CheckX(!IsGame(w),"reject unrelated window");
            var h=new ClassHint{name=Marshal.StringToHGlobalAnsi("test"),type=Marshal.StringToHGlobalAnsi("steam_app_1113560")};
            XSetClassHint(display,w,ref h);
            Marshal.FreeHGlobal(h.name); Marshal.FreeHGlobal(h.type);
            f.Start(0);
            CheckX(f.run.Active && f.game==w,"game focus");
            f.Tick(null,EventArgs.Empty);
            f.timer.Stop();
            CheckX(f.run.Active && f.screen.GetPixel(920,500).G==170,"screen capture and scaling: "+f.run.status);
            f.Send(119,false);
            CheckX(Down(119),"F8 detection");
            f.Send(119,true);
            f.run.phase=Phase.Fight;
            f.run.side=1;
            f.SetReel();
            CheckX(Down(83)&&Down(68),"reel S+D");
            XSetInputFocus(display,f.Handle,1,UIntPtr.Zero);
            XSync(display,0);
            f.Tick(null,EventArgs.Empty);
            CheckX(!f.run.Active && !Down(83) && !Down(68),"focus loss releases keys");
        }
    }
}
class LinuxTest { [STAThread] static void Main() { Fishing.Smoke(); } }
