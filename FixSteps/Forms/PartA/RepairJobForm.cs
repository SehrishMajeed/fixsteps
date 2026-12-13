using System;
using System.Data;
using System.Windows.Forms;
using FixSteps.BLL;
using FixSteps.Forms.Shared;
using FixSteps.Models;

namespace FixSteps.Forms.PartA
{
    public sealed class RepairJobForm : EditDialog
    {
        private readonly RepairService _service;
        private readonly ComboBox _device = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Display", ValueMember = "DeviceID", DropDownWidth = 620 };
        private readonly ComboBox _technician = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "FullName", ValueMember = "UserID" };
        private readonly NumericUpDown _estimate = new NumericUpDown { Maximum = 99999999.99m, DecimalPlaces = 2, ThousandsSeparator = true };
        private readonly NumericUpDown _advance = new NumericUpDown { Maximum = 99999999.99m, DecimalPlaces = 2, ThousandsSeparator = true };
        private readonly DateTimePicker _expected = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MMM-yyyy", Value = DateTime.Today.AddDays(2) };
        public string JobNumber { get; private set; }

        public RepairJobForm(UserSession user)
            : base("New repair intake", "Create a tracked repair job with estimate, advance, and assigned technician.")
        {
            _service = new RepairService(user);
            Height = 680;
            var devices = new DeviceService(user).Search("");
            devices.Columns.Add("Display", typeof(string), "Customer + ' — ' + Brand + ' ' + Model + ' — ' + IMEI");
            _device.DataSource = devices;

            var technicians = _service.Technicians();
            var empty = technicians.NewRow();
            empty["UserID"] = 0;
            empty["FullName"] = "Unassigned";
            technicians.Rows.InsertAt(empty, 0);
            _technician.DataSource = technicians;

            Field("DeviceID", "Customer / device", _device);
            TextField("ReportedIssue", "Reported issue", "", true);
            Field("EstimatedCost", "Estimate (Rs.)", _estimate);
            Field("AdvancePaid", "Advance (Rs.)", _advance);
            Field("ExpectedDate", "Expected date", _expected);
            Field("AssignedTo", "Technician", _technician);
        }

        protected override void SaveRecord()
        {
            int technician = _technician.SelectedValue == null ? 0 : (int)_technician.SelectedValue;
            JobNumber = _service.Create(new RepairJob
            {
                DeviceID = _device.SelectedValue == null ? 0 : (int)_device.SelectedValue,
                ReportedIssue = Value("ReportedIssue"),
                EstimatedCost = _estimate.Value,
                AdvancePaid = _advance.Value,
                ExpectedDate = _expected.Value,
                AssignedTo = technician == 0 ? (int?)null : technician
            });
        }
    }
}
