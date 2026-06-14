// Name: Luciano Lucatorto
// Date: 6/14/2026

using System;
using System.Windows.Forms;

namespace JoesAutomotive
{
    public partial class Form1 : Form
    {
        // constants for service costs
        const decimal OIL_CHANGE = 50m;
        const decimal LUBE_JOB = 40m;
        const decimal RADIATOR_FLUSH = 100m;
        const decimal TRANSMISSION_FLUSH = 120m;
        const decimal INSPECTION = 35m;
        const decimal MUFFLER_REPLACEMENT = 150m;
        const decimal TIRE_ROTATION = 25m;
        const decimal LABOR_RATE = 75m;
        const decimal TAX_RATE = 0.08m;

        public Form1()
        {
            InitializeComponent();

            // sets the default text for all of the summary group output labels
            lblTax.Text = "$0.00";
            lblTotal.Text = "$0.00";
            lblServiceLabor.Text = "$0.00";
            lblParts.Text = "$0.00";
        }

        // calculates the oil change charge
        private decimal OilChangeCharges()
        {
            if (chkOil.Checked)
                return OIL_CHANGE;
            else
                return 0;
        }

        // calculates the lube job charge
        private decimal LubeCharges()
        {
            if (chkLube.Checked)
                return LUBE_JOB;
            else
                return 0;
        }

        // calculates the radiator flush charge
        private decimal RadiatorCharges()
        {
            if (chkRadiator.Checked)
                return RADIATOR_FLUSH;
            else
                return 0;
        }

        // calculates the transmission flush charge
        private decimal TransmissionCharges()
        {
            if (chkTransmission.Checked)
                return TRANSMISSION_FLUSH;
            else
                return 0;
        }

        // calculates the inspection charge
        private decimal InspectionCharges()
        {
            if (chkInspection.Checked)
                return INSPECTION;
            else
                return 0;
        }

        // calculates the muffler replacement charge
        private decimal MufflerCharges()
        {
            if (chkMuffler.Checked)
                return MUFFLER_REPLACEMENT;
            else
                return 0;
        }

        // calculates the tire rotation charge
        private decimal TireCharges()
        {
            if (chkTire.Checked)
                return TIRE_ROTATION;
            else
                return 0;
        }

        // gets the part costs
        private decimal PartsCharges()
        {
            decimal parts;

            if (decimal.TryParse(txtParts.Text, out parts))
                return parts;
            else
                return 0;
        }

        // gets the labor costs
        private decimal LaborCharges()
        {
            decimal hours;

            if (decimal.TryParse(txtLabor.Text, out hours))
                return hours * LABOR_RATE;
            else
                return 0;
        }

        // calculates the tax on the amount of part that were used
        private decimal TaxCharges()
        {
            return PartsCharges() * TAX_RATE;
        }

        // calculates the service and the labor total charge
        private decimal ServiceLaborCharges()
        {
            return OilChangeCharges()
                + LubeCharges()
                + RadiatorCharges()
                + TransmissionCharges()
                + InspectionCharges()
                + MufflerCharges()
                + TireCharges()
                + LaborCharges();
        }

        // calculates the total bill
        private decimal TotalCharges()
        {
            return ServiceLaborCharges()
                + PartsCharges()
                + TaxCharges();
        }

        // clears all inputs and outputs
        private void ClearOilLube()
        {
            chkOil.Checked = false;
            chkLube.Checked = false;
            chkRadiator.Checked = false;
            chkTransmission.Checked = false;
            chkInspection.Checked = false;
            chkMuffler.Checked = false;
            chkTire.Checked = false;

            txtParts.Clear();
            txtLabor.Clear();

            lblTax.Text = "$0.00";
            lblTotal.Text = "$0.00";
            lblServiceLabor.Text = "$0.00";
            lblParts.Text = "$0.00";
        }

        // calculates and displays all of the charges and total fees
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            lblServiceLabor.Text = ServiceLaborCharges().ToString("C");
            lblParts.Text = PartsCharges().ToString("C");
            lblTax.Text = TaxCharges().ToString("C");
            lblTotal.Text = TotalCharges().ToString("C");
        }

        // clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearOilLube();
        }

        // exit application
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}