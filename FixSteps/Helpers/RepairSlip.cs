using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace FixSteps.Helpers
{
    public static class RepairSlip
    {
        public static PrintDocument Create(DataRow job)
        {
            var document=new PrintDocument { DocumentName="FixSteps intake "+job["JobNo"] };
            document.DefaultPageSettings.Margins=new Margins(55,55,55,55);
            document.PrintPage+=(s,e)=>Render(e.Graphics,e.MarginBounds,job);
            return document;
        }
        public static void Preview(IWin32Window owner,DataRow job)
        {
            using(var document=Create(job))
            using(var preview=new PrintPreviewDialog { Document=document,Width=1000,Height=760,UseAntiAlias=true }) preview.ShowDialog(owner);
        }
        public static void Render(Graphics graphics,Rectangle bounds,DataRow job)
        {
            using(var title=new Font("Segoe UI",25,FontStyle.Bold))
            using(var heading=new Font("Segoe UI",12,FontStyle.Bold))
            using(var body=new Font("Segoe UI",11))
            using(var blue=new SolidBrush(Theme.Primary))
            using(var grey=new SolidBrush(Theme.Secondary))
            using(var line=new Pen(Theme.Border))
            {
                float y=bounds.Top;
                graphics.DrawString("FixSteps",title,blue,bounds.Left,y); y+=44;
                graphics.DrawString("From broken to fixed.  |  REPAIR INTAKE",body,grey,bounds.Left,y); y+=44;
                graphics.DrawString(job["JobNo"].ToString(),heading,Brushes.Black,bounds.Left,y); y+=32;
                graphics.DrawLine(line,bounds.Left,y,bounds.Right,y); y+=22;
                foreach(var pair in new[]{new[]{"Customer","Customer"},new[]{"Phone","Mobile"},new[]{"Device","Device"},new[]{"IMEI","IMEI"},new[]{"ReportedIssue","Reported issue"},new[]{"ConditionNotes","Condition at intake"},new[]{"AccessoriesLeft","Accessories left"},new[]{"ExpectedDate","Expected date"},new[]{"EstimatedCost","Estimate (Rs.)"},new[]{"AdvancePaid","Advance (Rs.)"}})
                {
                    string value=job[pair[0]].ToString();
                    if(job[pair[0]] is DateTime) value=((DateTime)job[pair[0]]).ToString("dd-MMM-yyyy");
                    if(job[pair[0]] is decimal) value=((decimal)job[pair[0]]).ToString("N2");
                    if(string.IsNullOrWhiteSpace(value)) value="—";
                    float height=Math.Max(32,graphics.MeasureString(value,body,bounds.Width-175).Height+12);
                    graphics.DrawString(pair[1],heading,Brushes.Black,new RectangleF(bounds.Left,y,165,height));
                    graphics.DrawString(value,body,Brushes.Black,new RectangleF(bounds.Left+175,y,bounds.Width-175,height)); y+=height;
                }
                y+=20; graphics.DrawLine(line,bounds.Left,y,bounds.Right,y); y+=20;
                graphics.DrawString("This is an intake acknowledgement, not a final invoice.\nThe estimate may change after diagnosis. Keep this slip for collection.",body,grey,new RectangleF(bounds.Left,y,bounds.Width,80));
                graphics.DrawString("Customer signature: ____________________",body,Brushes.Black,bounds.Left,y+95);
            }
        }
    }
}
