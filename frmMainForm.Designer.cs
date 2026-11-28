namespace PizzaProject
{
    partial class frmMakeYourPizza
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMakeYourPizza));
            this.lblTilte = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.gbBoxSize = new System.Windows.Forms.GroupBox();
            this.lblLargPizzaValue = new System.Windows.Forms.Label();
            this.lblMeduimPizzaValue = new System.Windows.Forms.Label();
            this.lblSmallPizzaValue = new System.Windows.Forms.Label();
            this.rbLarg = new System.Windows.Forms.RadioButton();
            this.rbMeduim = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.gbCrust = new System.Windows.Forms.GroupBox();
            this.lblThikPizzaValue = new System.Windows.Forms.Label();
            this.lblThinPizzaValue = new System.Windows.Forms.Label();
            this.rbThikCrust = new System.Windows.Forms.RadioButton();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.gbToppings = new System.Windows.Forms.GroupBox();
            this.lblToppingsPizzaValue = new System.Windows.Forms.Label();
            this.chkGreenPeppers = new System.Windows.Forms.CheckBox();
            this.chkTomatoes = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkOnion = new System.Windows.Forms.CheckBox();
            this.chkExtraChees = new System.Windows.Forms.CheckBox();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.gbWhereToEat = new System.Windows.Forms.GroupBox();
            this.lblTakeOutValue = new System.Windows.Forms.Label();
            this.lblEatInValue = new System.Windows.Forms.Label();
            this.btnOrderPizza = new System.Windows.Forms.Button();
            this.btnResetForm = new System.Windows.Forms.Button();
            this.gbOrderSummary = new System.Windows.Forms.GroupBox();
            this.lblWhereToEatName = new System.Windows.Forms.Label();
            this.lblWhereToEat = new System.Windows.Forms.Label();
            this.lblTotalPriceValue = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblCurstTypeName = new System.Windows.Forms.Label();
            this.lblCurstType = new System.Windows.Forms.Label();
            this.lblToppingsNames = new System.Windows.Forms.Label();
            this.lblToppings = new System.Windows.Forms.Label();
            this.lblSizeName = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlAllContent = new System.Windows.Forms.Panel();
            this.ntfyOrderPizza = new System.Windows.Forms.NotifyIcon(this.components);
            this.nudNumberOfPizza = new System.Windows.Forms.NumericUpDown();
            this.lblNumberOfPizza = new System.Windows.Forms.Label();
            this.btnUserSettings = new System.Windows.Forms.Button();
            this.bntPizzaHisotry = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.gbBoxSize.SuspendLayout();
            this.gbCrust.SuspendLayout();
            this.gbToppings.SuspendLayout();
            this.gbWhereToEat.SuspendLayout();
            this.gbOrderSummary.SuspendLayout();
            this.pnlAllContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumberOfPizza)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTilte
            // 
            this.lblTilte.AutoSize = true;
            this.lblTilte.BackColor = System.Drawing.Color.Transparent;
            this.lblTilte.Font = new System.Drawing.Font("Script MT Bold", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTilte.ForeColor = System.Drawing.Color.Brown;
            this.lblTilte.Location = new System.Drawing.Point(270, 30);
            this.lblTilte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTilte.Name = "lblTilte";
            this.lblTilte.Size = new System.Drawing.Size(367, 58);
            this.lblTilte.TabIndex = 0;
            this.lblTilte.Text = "Make your Pizza";
            // 
            // gbBoxSize
            // 
            this.gbBoxSize.BackColor = System.Drawing.Color.LightGray;
            this.gbBoxSize.Controls.Add(this.lblLargPizzaValue);
            this.gbBoxSize.Controls.Add(this.lblMeduimPizzaValue);
            this.gbBoxSize.Controls.Add(this.lblSmallPizzaValue);
            this.gbBoxSize.Controls.Add(this.rbLarg);
            this.gbBoxSize.Controls.Add(this.rbMeduim);
            this.gbBoxSize.Controls.Add(this.rbSmall);
            this.gbBoxSize.Font = new System.Drawing.Font("Rubik", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbBoxSize.ForeColor = System.Drawing.Color.Brown;
            this.gbBoxSize.Location = new System.Drawing.Point(17, 32);
            this.gbBoxSize.Margin = new System.Windows.Forms.Padding(4);
            this.gbBoxSize.Name = "gbBoxSize";
            this.gbBoxSize.Padding = new System.Windows.Forms.Padding(4);
            this.gbBoxSize.Size = new System.Drawing.Size(209, 152);
            this.gbBoxSize.TabIndex = 0;
            this.gbBoxSize.TabStop = false;
            this.gbBoxSize.Text = "Select an Size:";
            // 
            // lblLargPizzaValue
            // 
            this.lblLargPizzaValue.AutoSize = true;
            this.lblLargPizzaValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblLargPizzaValue.Location = new System.Drawing.Point(99, 106);
            this.lblLargPizzaValue.Name = "lblLargPizzaValue";
            this.lblLargPizzaValue.Size = new System.Drawing.Size(78, 23);
            this.lblLargPizzaValue.TabIndex = 5;
            this.lblLargPizzaValue.Text = "LargValue";
            // 
            // lblMeduimPizzaValue
            // 
            this.lblMeduimPizzaValue.AutoSize = true;
            this.lblMeduimPizzaValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblMeduimPizzaValue.Location = new System.Drawing.Point(99, 72);
            this.lblMeduimPizzaValue.Name = "lblMeduimPizzaValue";
            this.lblMeduimPizzaValue.Size = new System.Drawing.Size(107, 23);
            this.lblMeduimPizzaValue.TabIndex = 4;
            this.lblMeduimPizzaValue.Text = "MeduimlValue";
            // 
            // lblSmallPizzaValue
            // 
            this.lblSmallPizzaValue.AutoSize = true;
            this.lblSmallPizzaValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblSmallPizzaValue.Location = new System.Drawing.Point(99, 38);
            this.lblSmallPizzaValue.Name = "lblSmallPizzaValue";
            this.lblSmallPizzaValue.Size = new System.Drawing.Size(86, 23);
            this.lblSmallPizzaValue.TabIndex = 3;
            this.lblSmallPizzaValue.Text = "SmallValue";
            // 
            // rbLarg
            // 
            this.rbLarg.AutoSize = true;
            this.rbLarg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbLarg.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbLarg.ForeColor = System.Drawing.Color.DarkRed;
            this.rbLarg.Location = new System.Drawing.Point(7, 106);
            this.rbLarg.Margin = new System.Windows.Forms.Padding(4);
            this.rbLarg.Name = "rbLarg";
            this.rbLarg.Size = new System.Drawing.Size(62, 20);
            this.rbLarg.TabIndex = 2;
            this.rbLarg.Tag = "15";
            this.rbLarg.Text = "Larg";
            this.rbLarg.UseVisualStyleBackColor = true;
            this.rbLarg.CheckedChanged += new System.EventHandler(this.rbLarg_CheckedChanged);
            // 
            // rbMeduim
            // 
            this.rbMeduim.AutoSize = true;
            this.rbMeduim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbMeduim.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMeduim.ForeColor = System.Drawing.Color.DarkRed;
            this.rbMeduim.Location = new System.Drawing.Point(7, 72);
            this.rbMeduim.Margin = new System.Windows.Forms.Padding(4);
            this.rbMeduim.Name = "rbMeduim";
            this.rbMeduim.Size = new System.Drawing.Size(85, 20);
            this.rbMeduim.TabIndex = 1;
            this.rbMeduim.Tag = "10";
            this.rbMeduim.Text = "Meduim";
            this.rbMeduim.UseVisualStyleBackColor = true;
            this.rbMeduim.CheckedChanged += new System.EventHandler(this.rbMeduim_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbSmall.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSmall.ForeColor = System.Drawing.Color.DarkRed;
            this.rbSmall.Location = new System.Drawing.Point(7, 38);
            this.rbSmall.Margin = new System.Windows.Forms.Padding(4);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(70, 20);
            this.rbSmall.TabIndex = 0;
            this.rbSmall.Tag = "5";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // gbCrust
            // 
            this.gbCrust.BackColor = System.Drawing.Color.LightGray;
            this.gbCrust.Controls.Add(this.lblThikPizzaValue);
            this.gbCrust.Controls.Add(this.lblThinPizzaValue);
            this.gbCrust.Controls.Add(this.rbThikCrust);
            this.gbCrust.Controls.Add(this.rbThinCrust);
            this.gbCrust.Font = new System.Drawing.Font("Rubik", 11.25F);
            this.gbCrust.ForeColor = System.Drawing.Color.Brown;
            this.gbCrust.Location = new System.Drawing.Point(17, 198);
            this.gbCrust.Margin = new System.Windows.Forms.Padding(4);
            this.gbCrust.Name = "gbCrust";
            this.gbCrust.Padding = new System.Windows.Forms.Padding(4);
            this.gbCrust.Size = new System.Drawing.Size(209, 119);
            this.gbCrust.TabIndex = 1;
            this.gbCrust.TabStop = false;
            this.gbCrust.Text = "Select an crust type";
            // 
            // lblThikPizzaValue
            // 
            this.lblThikPizzaValue.AutoSize = true;
            this.lblThikPizzaValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblThikPizzaValue.Location = new System.Drawing.Point(124, 66);
            this.lblThikPizzaValue.Name = "lblThikPizzaValue";
            this.lblThikPizzaValue.Size = new System.Drawing.Size(115, 23);
            this.lblThikPizzaValue.TabIndex = 11;
            this.lblThikPizzaValue.Text = "ThikPizzaValue";
            // 
            // lblThinPizzaValue
            // 
            this.lblThinPizzaValue.AutoSize = true;
            this.lblThinPizzaValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblThinPizzaValue.Location = new System.Drawing.Point(124, 38);
            this.lblThinPizzaValue.Name = "lblThinPizzaValue";
            this.lblThinPizzaValue.Size = new System.Drawing.Size(116, 23);
            this.lblThinPizzaValue.TabIndex = 6;
            this.lblThinPizzaValue.Text = "ThinPizzaValue";
            // 
            // rbThikCrust
            // 
            this.rbThikCrust.AutoSize = true;
            this.rbThikCrust.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbThikCrust.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbThikCrust.ForeColor = System.Drawing.Color.DarkRed;
            this.rbThikCrust.Location = new System.Drawing.Point(7, 72);
            this.rbThikCrust.Margin = new System.Windows.Forms.Padding(4);
            this.rbThikCrust.Name = "rbThikCrust";
            this.rbThikCrust.Size = new System.Drawing.Size(110, 20);
            this.rbThikCrust.TabIndex = 10;
            this.rbThikCrust.Tag = "15";
            this.rbThikCrust.Text = "Thik Crust";
            this.rbThikCrust.UseVisualStyleBackColor = true;
            this.rbThikCrust.CheckedChanged += new System.EventHandler(this.rbThikCrust_CheckedChanged);
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbThinCrust.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbThinCrust.ForeColor = System.Drawing.Color.DarkRed;
            this.rbThinCrust.Location = new System.Drawing.Point(7, 38);
            this.rbThinCrust.Margin = new System.Windows.Forms.Padding(4);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(110, 20);
            this.rbThinCrust.TabIndex = 9;
            this.rbThinCrust.Tag = "10";
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.rbThinCrust_CheckedChanged);
            // 
            // gbToppings
            // 
            this.gbToppings.BackColor = System.Drawing.Color.LightGray;
            this.gbToppings.Controls.Add(this.lblToppingsPizzaValue);
            this.gbToppings.Controls.Add(this.chkGreenPeppers);
            this.gbToppings.Controls.Add(this.chkTomatoes);
            this.gbToppings.Controls.Add(this.chkOlives);
            this.gbToppings.Controls.Add(this.chkMushrooms);
            this.gbToppings.Controls.Add(this.chkOnion);
            this.gbToppings.Controls.Add(this.chkExtraChees);
            this.gbToppings.Font = new System.Drawing.Font("Rubik", 11.25F);
            this.gbToppings.ForeColor = System.Drawing.Color.Brown;
            this.gbToppings.Location = new System.Drawing.Point(247, 32);
            this.gbToppings.Margin = new System.Windows.Forms.Padding(4);
            this.gbToppings.Name = "gbToppings";
            this.gbToppings.Padding = new System.Windows.Forms.Padding(4);
            this.gbToppings.Size = new System.Drawing.Size(297, 152);
            this.gbToppings.TabIndex = 2;
            this.gbToppings.TabStop = false;
            this.gbToppings.Tag = "5";
            this.gbToppings.Text = "Toppings";
            // 
            // lblToppingsPizzaValue
            // 
            this.lblToppingsPizzaValue.AutoSize = true;
            this.lblToppingsPizzaValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblToppingsPizzaValue.Location = new System.Drawing.Point(3, 130);
            this.lblToppingsPizzaValue.Name = "lblToppingsPizzaValue";
            this.lblToppingsPizzaValue.Size = new System.Drawing.Size(142, 23);
            this.lblToppingsPizzaValue.TabIndex = 14;
            this.lblToppingsPizzaValue.Text = "ToppingPizzaValue";
            // 
            // chkGreenPeppers
            // 
            this.chkGreenPeppers.BackColor = System.Drawing.Color.LightGray;
            this.chkGreenPeppers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkGreenPeppers.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkGreenPeppers.ForeColor = System.Drawing.Color.DarkRed;
            this.chkGreenPeppers.Location = new System.Drawing.Point(143, 100);
            this.chkGreenPeppers.Margin = new System.Windows.Forms.Padding(4);
            this.chkGreenPeppers.Name = "chkGreenPeppers";
            this.chkGreenPeppers.Size = new System.Drawing.Size(161, 26);
            this.chkGreenPeppers.TabIndex = 8;
            this.chkGreenPeppers.Tag = "5";
            this.chkGreenPeppers.Text = "Green Peppers";
            this.chkGreenPeppers.UseVisualStyleBackColor = false;
            this.chkGreenPeppers.CheckedChanged += new System.EventHandler(this.chkGreenPeppers_CheckedChanged);
            // 
            // chkTomatoes
            // 
            this.chkTomatoes.BackColor = System.Drawing.Color.LightGray;
            this.chkTomatoes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkTomatoes.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTomatoes.ForeColor = System.Drawing.Color.DarkRed;
            this.chkTomatoes.Location = new System.Drawing.Point(8, 100);
            this.chkTomatoes.Margin = new System.Windows.Forms.Padding(4);
            this.chkTomatoes.Name = "chkTomatoes";
            this.chkTomatoes.Size = new System.Drawing.Size(138, 26);
            this.chkTomatoes.TabIndex = 5;
            this.chkTomatoes.Tag = "5";
            this.chkTomatoes.Text = "Tomatoes";
            this.chkTomatoes.UseVisualStyleBackColor = false;
            this.chkTomatoes.CheckedChanged += new System.EventHandler(this.chkTomatoes_CheckedChanged);
            // 
            // chkOlives
            // 
            this.chkOlives.BackColor = System.Drawing.Color.LightGray;
            this.chkOlives.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkOlives.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOlives.ForeColor = System.Drawing.Color.DarkRed;
            this.chkOlives.Location = new System.Drawing.Point(143, 66);
            this.chkOlives.Margin = new System.Windows.Forms.Padding(4);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(84, 26);
            this.chkOlives.TabIndex = 7;
            this.chkOlives.Tag = "5";
            this.chkOlives.Text = "Olives";
            this.chkOlives.UseVisualStyleBackColor = false;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            // 
            // chkMushrooms
            // 
            this.chkMushrooms.BackColor = System.Drawing.Color.LightGray;
            this.chkMushrooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkMushrooms.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkMushrooms.ForeColor = System.Drawing.Color.DarkRed;
            this.chkMushrooms.Location = new System.Drawing.Point(8, 66);
            this.chkMushrooms.Margin = new System.Windows.Forms.Padding(4);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(138, 26);
            this.chkMushrooms.TabIndex = 4;
            this.chkMushrooms.Tag = "5";
            this.chkMushrooms.Text = "Mushrooms";
            this.chkMushrooms.UseVisualStyleBackColor = false;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);
            // 
            // chkOnion
            // 
            this.chkOnion.AutoSize = true;
            this.chkOnion.BackColor = System.Drawing.Color.LightGray;
            this.chkOnion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkOnion.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOnion.ForeColor = System.Drawing.Color.DarkRed;
            this.chkOnion.Location = new System.Drawing.Point(143, 38);
            this.chkOnion.Margin = new System.Windows.Forms.Padding(4);
            this.chkOnion.Name = "chkOnion";
            this.chkOnion.Size = new System.Drawing.Size(72, 20);
            this.chkOnion.TabIndex = 6;
            this.chkOnion.Tag = "5";
            this.chkOnion.Text = "Onion";
            this.chkOnion.UseVisualStyleBackColor = false;
            this.chkOnion.CheckedChanged += new System.EventHandler(this.chkOnion_CheckedChanged);
            // 
            // chkExtraChees
            // 
            this.chkExtraChees.AutoSize = true;
            this.chkExtraChees.BackColor = System.Drawing.Color.LightGray;
            this.chkExtraChees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkExtraChees.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkExtraChees.ForeColor = System.Drawing.Color.DarkRed;
            this.chkExtraChees.Location = new System.Drawing.Point(8, 38);
            this.chkExtraChees.Margin = new System.Windows.Forms.Padding(4);
            this.chkExtraChees.Name = "chkExtraChees";
            this.chkExtraChees.Size = new System.Drawing.Size(118, 20);
            this.chkExtraChees.TabIndex = 3;
            this.chkExtraChees.Tag = "5";
            this.chkExtraChees.Text = "Extra Chees";
            this.chkExtraChees.UseVisualStyleBackColor = false;
            this.chkExtraChees.CheckedChanged += new System.EventHandler(this.chkExtraChees_CheckedChanged);
            // 
            // rbEatIn
            // 
            this.rbEatIn.AutoSize = true;
            this.rbEatIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbEatIn.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbEatIn.ForeColor = System.Drawing.Color.DarkRed;
            this.rbEatIn.Location = new System.Drawing.Point(7, 37);
            this.rbEatIn.Margin = new System.Windows.Forms.Padding(4);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(71, 20);
            this.rbEatIn.TabIndex = 11;
            this.rbEatIn.TabStop = true;
            this.rbEatIn.Tag = "20";
            this.rbEatIn.Text = "Eat In";
            this.rbEatIn.UseVisualStyleBackColor = true;
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.rbEatIn_CheckedChanged);
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbTakeOut.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTakeOut.ForeColor = System.Drawing.Color.DarkRed;
            this.rbTakeOut.Location = new System.Drawing.Point(7, 65);
            this.rbTakeOut.Margin = new System.Windows.Forms.Padding(4);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(97, 20);
            this.rbTakeOut.TabIndex = 12;
            this.rbTakeOut.TabStop = true;
            this.rbTakeOut.Tag = "15";
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.rbEatOut_CheckedChanged);
            // 
            // gbWhereToEat
            // 
            this.gbWhereToEat.BackColor = System.Drawing.Color.LightGray;
            this.gbWhereToEat.Controls.Add(this.lblTakeOutValue);
            this.gbWhereToEat.Controls.Add(this.lblEatInValue);
            this.gbWhereToEat.Controls.Add(this.rbEatIn);
            this.gbWhereToEat.Controls.Add(this.rbTakeOut);
            this.gbWhereToEat.Font = new System.Drawing.Font("Rubik", 11.25F);
            this.gbWhereToEat.ForeColor = System.Drawing.Color.Brown;
            this.gbWhereToEat.Location = new System.Drawing.Point(247, 205);
            this.gbWhereToEat.Name = "gbWhereToEat";
            this.gbWhereToEat.Size = new System.Drawing.Size(297, 112);
            this.gbWhereToEat.TabIndex = 3;
            this.gbWhereToEat.TabStop = false;
            this.gbWhereToEat.Text = "Where to Eat?";
            // 
            // lblTakeOutValue
            // 
            this.lblTakeOutValue.AutoSize = true;
            this.lblTakeOutValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblTakeOutValue.Location = new System.Drawing.Point(116, 68);
            this.lblTakeOutValue.Name = "lblTakeOutValue";
            this.lblTakeOutValue.Size = new System.Drawing.Size(105, 23);
            this.lblTakeOutValue.TabIndex = 13;
            this.lblTakeOutValue.Text = "TakeOutValue";
            // 
            // lblEatInValue
            // 
            this.lblEatInValue.AutoSize = true;
            this.lblEatInValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblEatInValue.Location = new System.Drawing.Point(116, 37);
            this.lblEatInValue.Name = "lblEatInValue";
            this.lblEatInValue.Size = new System.Drawing.Size(83, 23);
            this.lblEatInValue.TabIndex = 12;
            this.lblEatInValue.Text = "EatInValue";
            // 
            // btnOrderPizza
            // 
            this.btnOrderPizza.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOrderPizza.Font = new System.Drawing.Font("Rubik", 15F);
            this.btnOrderPizza.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnOrderPizza.Location = new System.Drawing.Point(585, 488);
            this.btnOrderPizza.Name = "btnOrderPizza";
            this.btnOrderPizza.Size = new System.Drawing.Size(133, 44);
            this.btnOrderPizza.TabIndex = 13;
            this.btnOrderPizza.Text = "Order Pizza";
            this.btnOrderPizza.UseVisualStyleBackColor = true;
            this.btnOrderPizza.Click += new System.EventHandler(this.btnOrderPizza_Click);
            // 
            // btnResetForm
            // 
            this.btnResetForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnResetForm.Font = new System.Drawing.Font("Rubik", 16F);
            this.btnResetForm.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnResetForm.Location = new System.Drawing.Point(746, 488);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(154, 44);
            this.btnResetForm.TabIndex = 14;
            this.btnResetForm.Text = "Reset Form";
            this.btnResetForm.UseVisualStyleBackColor = true;
            this.btnResetForm.Click += new System.EventHandler(this.btnResetForm_Click);
            // 
            // gbOrderSummary
            // 
            this.gbOrderSummary.BackColor = System.Drawing.Color.LightGray;
            this.gbOrderSummary.Controls.Add(this.lblWhereToEatName);
            this.gbOrderSummary.Controls.Add(this.lblWhereToEat);
            this.gbOrderSummary.Controls.Add(this.lblTotalPriceValue);
            this.gbOrderSummary.Controls.Add(this.lblTotalPrice);
            this.gbOrderSummary.Controls.Add(this.lblCurstTypeName);
            this.gbOrderSummary.Controls.Add(this.lblCurstType);
            this.gbOrderSummary.Controls.Add(this.lblToppingsNames);
            this.gbOrderSummary.Controls.Add(this.lblToppings);
            this.gbOrderSummary.Controls.Add(this.lblSizeName);
            this.gbOrderSummary.Controls.Add(this.lblSize);
            this.gbOrderSummary.Font = new System.Drawing.Font("Rubik", 11.25F);
            this.gbOrderSummary.Location = new System.Drawing.Point(573, 32);
            this.gbOrderSummary.Name = "gbOrderSummary";
            this.gbOrderSummary.Size = new System.Drawing.Size(317, 285);
            this.gbOrderSummary.TabIndex = 32;
            this.gbOrderSummary.TabStop = false;
            this.gbOrderSummary.Text = "Order Summary";
            // 
            // lblWhereToEatName
            // 
            this.lblWhereToEatName.AutoSize = true;
            this.lblWhereToEatName.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblWhereToEatName.Font = new System.Drawing.Font("Rubik", 11.25F);
            this.lblWhereToEatName.Location = new System.Drawing.Point(157, 196);
            this.lblWhereToEatName.Name = "lblWhereToEatName";
            this.lblWhereToEatName.Size = new System.Drawing.Size(0, 23);
            this.lblWhereToEatName.TabIndex = 32;
            // 
            // lblWhereToEat
            // 
            this.lblWhereToEat.AutoSize = true;
            this.lblWhereToEat.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblWhereToEat.Font = new System.Drawing.Font("Lucida Bright", 14.25F, System.Drawing.FontStyle.Underline);
            this.lblWhereToEat.Location = new System.Drawing.Point(22, 194);
            this.lblWhereToEat.Name = "lblWhereToEat";
            this.lblWhereToEat.Size = new System.Drawing.Size(138, 22);
            this.lblWhereToEat.TabIndex = 31;
            this.lblWhereToEat.Text = "Where To Eat:";
            // 
            // lblTotalPriceValue
            // 
            this.lblTotalPriceValue.AutoSize = true;
            this.lblTotalPriceValue.Font = new System.Drawing.Font("Rubik Medium", 21.75F, System.Drawing.FontStyle.Bold);
            this.lblTotalPriceValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblTotalPriceValue.Location = new System.Drawing.Point(142, 232);
            this.lblTotalPriceValue.Name = "lblTotalPriceValue";
            this.lblTotalPriceValue.Size = new System.Drawing.Size(60, 45);
            this.lblTotalPriceValue.TabIndex = 30;
            this.lblTotalPriceValue.Tag = "0";
            this.lblTotalPriceValue.Text = "$0";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblTotalPrice.Font = new System.Drawing.Font("Lucida Bright", 14.25F, System.Drawing.FontStyle.Underline);
            this.lblTotalPrice.Location = new System.Drawing.Point(21, 239);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(115, 22);
            this.lblTotalPrice.TabIndex = 28;
            this.lblTotalPrice.Text = "Total Price:";
            // 
            // lblCurstTypeName
            // 
            this.lblCurstTypeName.AutoSize = true;
            this.lblCurstTypeName.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblCurstTypeName.Font = new System.Drawing.Font("Rubik", 11.25F);
            this.lblCurstTypeName.Location = new System.Drawing.Point(137, 153);
            this.lblCurstTypeName.Name = "lblCurstTypeName";
            this.lblCurstTypeName.Size = new System.Drawing.Size(0, 23);
            this.lblCurstTypeName.TabIndex = 27;
            // 
            // lblCurstType
            // 
            this.lblCurstType.AutoSize = true;
            this.lblCurstType.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblCurstType.Font = new System.Drawing.Font("Lucida Bright", 14.25F, System.Drawing.FontStyle.Underline);
            this.lblCurstType.Location = new System.Drawing.Point(22, 151);
            this.lblCurstType.Name = "lblCurstType";
            this.lblCurstType.Size = new System.Drawing.Size(116, 22);
            this.lblCurstType.TabIndex = 26;
            this.lblCurstType.Text = "Curst Type:";
            // 
            // lblToppingsNames
            // 
            this.lblToppingsNames.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblToppingsNames.Font = new System.Drawing.Font("Rubik", 11.25F);
            this.lblToppingsNames.Location = new System.Drawing.Point(22, 100);
            this.lblToppingsNames.Name = "lblToppingsNames";
            this.lblToppingsNames.Size = new System.Drawing.Size(279, 53);
            this.lblToppingsNames.TabIndex = 25;
            this.lblToppingsNames.Text = "TopingValue";
            // 
            // lblToppings
            // 
            this.lblToppings.AutoSize = true;
            this.lblToppings.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblToppings.Font = new System.Drawing.Font("Lucida Bright", 14.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToppings.Location = new System.Drawing.Point(22, 78);
            this.lblToppings.Name = "lblToppings";
            this.lblToppings.Size = new System.Drawing.Size(102, 22);
            this.lblToppings.TabIndex = 24;
            this.lblToppings.Text = "Toppings:";
            // 
            // lblSizeName
            // 
            this.lblSizeName.AutoSize = true;
            this.lblSizeName.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblSizeName.Font = new System.Drawing.Font("Rubik", 11.25F);
            this.lblSizeName.Location = new System.Drawing.Point(70, 35);
            this.lblSizeName.Name = "lblSizeName";
            this.lblSizeName.Size = new System.Drawing.Size(95, 23);
            this.lblSizeName.TabIndex = 23;
            this.lblSizeName.Text = "lblSizeName";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblSize.Font = new System.Drawing.Font("Lucida Bright", 14.25F, System.Drawing.FontStyle.Underline);
            this.lblSize.Location = new System.Drawing.Point(22, 33);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(53, 22);
            this.lblSize.TabIndex = 21;
            this.lblSize.Text = "Size:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rubik", 11F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.SteelBlue;
            this.label1.Location = new System.Drawing.Point(53, 488);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(438, 46);
            this.label1.TabIndex = 30;
            this.label1.Text = "Made with love. We hope you enjoy the learning journey. \r\nLittle effort each day " +
    "will leadlead to great achievements.";
            // 
            // pnlAllContent
            // 
            this.pnlAllContent.Controls.Add(this.gbOrderSummary);
            this.pnlAllContent.Controls.Add(this.gbWhereToEat);
            this.pnlAllContent.Controls.Add(this.gbToppings);
            this.pnlAllContent.Controls.Add(this.gbCrust);
            this.pnlAllContent.Controls.Add(this.gbBoxSize);
            this.pnlAllContent.Location = new System.Drawing.Point(12, 146);
            this.pnlAllContent.Name = "pnlAllContent";
            this.pnlAllContent.Size = new System.Drawing.Size(912, 333);
            this.pnlAllContent.TabIndex = 33;
            // 
            // ntfyOrderPizza
            // 
            this.ntfyOrderPizza.BalloonTipText = "efef";
            this.ntfyOrderPizza.BalloonTipTitle = "efef";
            this.ntfyOrderPizza.Text = "notifyIcon1";
            this.ntfyOrderPizza.Visible = true;
            // 
            // nudNumberOfPizza
            // 
            this.nudNumberOfPizza.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nudNumberOfPizza.Font = new System.Drawing.Font("Rubik ExtraBold", 12F, System.Drawing.FontStyle.Bold);
            this.nudNumberOfPizza.ForeColor = System.Drawing.Color.Brown;
            this.nudNumberOfPizza.Location = new System.Drawing.Point(12, 114);
            this.nudNumberOfPizza.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudNumberOfPizza.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNumberOfPizza.Name = "nudNumberOfPizza";
            this.nudNumberOfPizza.Size = new System.Drawing.Size(94, 26);
            this.nudNumberOfPizza.TabIndex = 34;
            this.nudNumberOfPizza.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudNumberOfPizza.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblNumberOfPizza
            // 
            this.lblNumberOfPizza.AutoSize = true;
            this.lblNumberOfPizza.Font = new System.Drawing.Font("Rubik ExtraBold", 12F, System.Drawing.FontStyle.Bold);
            this.lblNumberOfPizza.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblNumberOfPizza.Location = new System.Drawing.Point(128, 116);
            this.lblNumberOfPizza.Name = "lblNumberOfPizza";
            this.lblNumberOfPizza.Size = new System.Drawing.Size(327, 24);
            this.lblNumberOfPizza.TabIndex = 35;
            this.lblNumberOfPizza.Text = "Select number of pizzas that you want";
            // 
            // btnUserSettings
            // 
            this.btnUserSettings.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnUserSettings.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Bold);
            this.btnUserSettings.ForeColor = System.Drawing.Color.Brown;
            this.btnUserSettings.Location = new System.Drawing.Point(793, 30);
            this.btnUserSettings.Name = "btnUserSettings";
            this.btnUserSettings.Size = new System.Drawing.Size(128, 44);
            this.btnUserSettings.TabIndex = 36;
            this.btnUserSettings.Text = "User Settings";
            this.btnUserSettings.UseVisualStyleBackColor = true;
            this.btnUserSettings.Click += new System.EventHandler(this.btnUserSettings_Click);
            // 
            // bntPizzaHisotry
            // 
            this.bntPizzaHisotry.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bntPizzaHisotry.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Bold);
            this.bntPizzaHisotry.ForeColor = System.Drawing.Color.Brown;
            this.bntPizzaHisotry.Location = new System.Drawing.Point(793, 80);
            this.bntPizzaHisotry.Name = "bntPizzaHisotry";
            this.bntPizzaHisotry.Size = new System.Drawing.Size(128, 43);
            this.bntPizzaHisotry.TabIndex = 37;
            this.bntPizzaHisotry.Text = "Order History";
            this.bntPizzaHisotry.UseVisualStyleBackColor = true;
            this.bntPizzaHisotry.Click += new System.EventHandler(this.bntLogHisotry_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLogout.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.Brown;
            this.btnLogout.Location = new System.Drawing.Point(12, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(85, 44);
            this.btnLogout.TabIndex = 38;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // frmMakeYourPizza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(930, 589);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.bntPizzaHisotry);
            this.Controls.Add(this.btnUserSettings);
            this.Controls.Add(this.lblNumberOfPizza);
            this.Controls.Add(this.nudNumberOfPizza);
            this.Controls.Add(this.pnlAllContent);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.btnOrderPizza);
            this.Controls.Add(this.lblTilte);
            this.Font = new System.Drawing.Font("Rubik ExtraBold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMakeYourPizza";
            this.Text = "Pizza";
            this.Load += new System.EventHandler(this.frmMakeYourPizza_Load);
            this.gbBoxSize.ResumeLayout(false);
            this.gbBoxSize.PerformLayout();
            this.gbCrust.ResumeLayout(false);
            this.gbCrust.PerformLayout();
            this.gbToppings.ResumeLayout(false);
            this.gbToppings.PerformLayout();
            this.gbWhereToEat.ResumeLayout(false);
            this.gbWhereToEat.PerformLayout();
            this.gbOrderSummary.ResumeLayout(false);
            this.gbOrderSummary.PerformLayout();
            this.pnlAllContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudNumberOfPizza)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTilte;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox gbBoxSize;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.RadioButton rbMeduim;
        private System.Windows.Forms.RadioButton rbLarg;
        private System.Windows.Forms.GroupBox gbCrust;
        private System.Windows.Forms.RadioButton rbThikCrust;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.GroupBox gbToppings;
        private System.Windows.Forms.CheckBox chkGreenPeppers;
        private System.Windows.Forms.CheckBox chkTomatoes;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkOnion;
        private System.Windows.Forms.CheckBox chkExtraChees;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.GroupBox gbWhereToEat;
        private System.Windows.Forms.Button btnOrderPizza;
        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.GroupBox gbOrderSummary;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label lblCurstTypeName;
        private System.Windows.Forms.Label lblCurstType;
        private System.Windows.Forms.Label lblToppingsNames;
        private System.Windows.Forms.Label lblToppings;
        private System.Windows.Forms.Label lblSizeName;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalPriceValue;
        private System.Windows.Forms.Label lblWhereToEat;
        private System.Windows.Forms.Label lblWhereToEatName;
        private System.Windows.Forms.Panel pnlAllContent;
        private System.Windows.Forms.Label lblLargPizzaValue;
        private System.Windows.Forms.Label lblMeduimPizzaValue;
        private System.Windows.Forms.Label lblSmallPizzaValue;
        private System.Windows.Forms.Label lblThikPizzaValue;
        private System.Windows.Forms.Label lblThinPizzaValue;
        private System.Windows.Forms.Label lblToppingsPizzaValue;
        private System.Windows.Forms.Label lblTakeOutValue;
        private System.Windows.Forms.Label lblEatInValue;
        private System.Windows.Forms.NotifyIcon ntfyOrderPizza;
        private System.Windows.Forms.NumericUpDown nudNumberOfPizza;
        private System.Windows.Forms.Label lblNumberOfPizza;
        private System.Windows.Forms.Button btnUserSettings;
        private System.Windows.Forms.Button bntPizzaHisotry;
        private System.Windows.Forms.Button btnLogout;
    }
}

