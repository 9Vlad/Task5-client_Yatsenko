using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task5_client_Yatsenko
{
    public partial class Form1 : Form
    {
        NamedPipeClientStream pipe;
        StreamReader reader;

        public Form1()
        {
            Text = "Client";

            pipe = new NamedPipeClientStream(".", "colorPipe", PipeDirection.In);
            pipe.Connect();

            reader = new StreamReader(pipe);

            System.Threading.Tasks.Task.Run(() => Listen());
        }

        private void Listen()
        {
            while (true)
            {
                string line = reader.ReadLine();
                if (line == null) break;

                string[] parts = line.Split(',');
                int r = int.Parse(parts[0]);
                int g = int.Parse(parts[1]);
                int b = int.Parse(parts[2]);

                int r2 = 255 - r;
                int g2 = 255 - g;
                int b2 = 255 - b;

                this.Invoke((MethodInvoker)(() =>
                {
                    this.BackColor = Color.FromArgb(r2, g2, b2);
                }));
            }
        }
    }
}
