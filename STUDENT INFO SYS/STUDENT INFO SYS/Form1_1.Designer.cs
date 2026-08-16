namespace STUDENT_INFO_SYS
{
    partial class Form1_1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1_1));
            this.txtContactNum = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpBday = new System.Windows.Forms.DateTimePicker();
            this.numAge = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbYearLvl = new System.Windows.Forms.ComboBox();
            this.txtSnum = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMname = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtFname = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtLname = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbSkill3 = new System.Windows.Forms.ComboBox();
            this.cmbSkill2 = new System.Windows.Forms.ComboBox();
            this.cmbSkill1 = new System.Windows.Forms.ComboBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.txtFatherNum = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtFatherOccupation = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtFatherName = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtMotherNum = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtMotherOccupation = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtMotherName = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.btnUpload1 = new System.Windows.Forms.Button();
            this.picImage1 = new System.Windows.Forms.PictureBox();
            this.btnUpload = new System.Windows.Forms.Button();
            this.picImage = new System.Windows.Forms.PictureBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.label32 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.btnUpload3 = new System.Windows.Forms.Button();
            this.picImage3 = new System.Windows.Forms.PictureBox();
            this.btnUpload2 = new System.Windows.Forms.Button();
            this.picImage2 = new System.Windows.Forms.PictureBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImage1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImage3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImage2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // txtContactNum
            // 
            this.txtContactNum.Location = new System.Drawing.Point(262, 176);
            this.txtContactNum.Name = "txtContactNum";
            this.txtContactNum.Size = new System.Drawing.Size(189, 23);
            this.txtContactNum.TabIndex = 52;
            this.txtContactNum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContactNum_KeyPress);
            this.txtContactNum.Validating += new System.ComponentModel.CancelEventHandler(this.txtContactNum_Validating);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label13.ForeColor = System.Drawing.SystemColors.Window;
            this.label13.Location = new System.Drawing.Point(259, 156);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(104, 17);
            this.label13.TabIndex = 51;
            this.label13.Text = "Contact Number";
            this.label13.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(475, 233);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(200, 34);
            this.txtAddress.TabIndex = 50;
            this.txtAddress.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAddress_KeyPress);
            this.txtAddress.Validating += new System.ComponentModel.CancelEventHandler(this.txtAddress_Validating);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label12.ForeColor = System.Drawing.SystemColors.Window;
            this.label12.Location = new System.Drawing.Point(472, 213);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(56, 17);
            this.label12.TabIndex = 49;
            this.label12.Text = "Address";
            this.label12.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // rbFemale
            // 
            this.rbFemale.AutoSize = true;
            this.rbFemale.ForeColor = System.Drawing.SystemColors.Window;
            this.rbFemale.Location = new System.Drawing.Point(534, 180);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(63, 19);
            this.rbFemale.TabIndex = 48;
            this.rbFemale.TabStop = true;
            this.rbFemale.Text = "Female";
            this.rbFemale.UseVisualStyleBackColor = true;
            // 
            // rbMale
            // 
            this.rbMale.AutoSize = true;
            this.rbMale.ForeColor = System.Drawing.SystemColors.Window;
            this.rbMale.Location = new System.Drawing.Point(477, 180);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(51, 19);
            this.rbMale.TabIndex = 47;
            this.rbMale.TabStop = true;
            this.rbMale.Text = "Male";
            this.rbMale.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label11.ForeColor = System.Drawing.SystemColors.Window;
            this.label11.Location = new System.Drawing.Point(475, 156);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(28, 17);
            this.label11.TabIndex = 46;
            this.label11.Text = "Sex";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label10.ForeColor = System.Drawing.SystemColors.Window;
            this.label10.Location = new System.Drawing.Point(473, 97);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(60, 17);
            this.label10.TabIndex = 45;
            this.label10.Text = "Birthdate";
            // 
            // dtpBday
            // 
            this.dtpBday.Location = new System.Drawing.Point(475, 119);
            this.dtpBday.MaxDate = new System.DateTime(2007, 12, 31, 0, 0, 0, 0);
            this.dtpBday.MinDate = new System.DateTime(1982, 1, 1, 0, 0, 0, 0);
            this.dtpBday.Name = "dtpBday";
            this.dtpBday.Size = new System.Drawing.Size(200, 23);
            this.dtpBday.TabIndex = 44;
            this.dtpBday.Value = new System.DateTime(2007, 12, 31, 0, 0, 0, 0);
            // 
            // numAge
            // 
            this.numAge.Location = new System.Drawing.Point(376, 234);
            this.numAge.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.numAge.Minimum = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.numAge.Name = "numAge";
            this.numAge.Size = new System.Drawing.Size(75, 23);
            this.numAge.TabIndex = 43;
            this.numAge.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.numAge.Validating += new System.ComponentModel.CancelEventHandler(this.numAge_Validating);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label9.ForeColor = System.Drawing.SystemColors.Window;
            this.label9.Location = new System.Drawing.Point(375, 214);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(31, 17);
            this.label9.TabIndex = 42;
            this.label9.Text = "Age";
            this.label9.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label8.ForeColor = System.Drawing.SystemColors.Window;
            this.label8.Location = new System.Drawing.Point(259, 214);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 17);
            this.label8.TabIndex = 41;
            this.label8.Text = "Year Level";
            this.label8.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // cmbYearLvl
            // 
            this.cmbYearLvl.FormattingEnabled = true;
            this.cmbYearLvl.Items.AddRange(new object[] {
            "1st",
            "2nd",
            "3rd",
            "4th",
            "5th"});
            this.cmbYearLvl.Location = new System.Drawing.Point(262, 234);
            this.cmbYearLvl.Name = "cmbYearLvl";
            this.cmbYearLvl.Size = new System.Drawing.Size(101, 23);
            this.cmbYearLvl.TabIndex = 40;
            this.cmbYearLvl.Validating += new System.ComponentModel.CancelEventHandler(this.cmbYearLvl_Validating);
            // 
            // txtSnum
            // 
            this.txtSnum.Location = new System.Drawing.Point(262, 119);
            this.txtSnum.Name = "txtSnum";
            this.txtSnum.Size = new System.Drawing.Size(189, 23);
            this.txtSnum.TabIndex = 39;
            this.txtSnum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSnum_KeyPress);
            this.txtSnum.Validating += new System.ComponentModel.CancelEventHandler(this.txtSnum_Validating);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label7.ForeColor = System.Drawing.SystemColors.Window;
            this.label7.Location = new System.Drawing.Point(259, 97);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 17);
            this.label7.TabIndex = 38;
            this.label7.Text = "Student Number";
            this.label7.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(46, 292);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(189, 23);
            this.txtEmail.TabIndex = 37;
            this.txtEmail.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmail_KeyPress);
            this.txtEmail.Validating += new System.ComponentModel.CancelEventHandler(this.txtEmail_Validating);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label6.ForeColor = System.Drawing.SystemColors.Window;
            this.label6.Location = new System.Drawing.Point(43, 272);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 17);
            this.label6.TabIndex = 36;
            this.label6.Text = "Email";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = System.Drawing.SystemColors.Window;
            this.label1.Location = new System.Drawing.Point(46, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 21);
            this.label1.TabIndex = 28;
            this.label1.Text = "1. Personal Information";
            // 
            // txtMname
            // 
            this.txtMname.Location = new System.Drawing.Point(46, 234);
            this.txtMname.Name = "txtMname";
            this.txtMname.Size = new System.Drawing.Size(189, 23);
            this.txtMname.TabIndex = 35;
            this.txtMname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMname_KeyPress);
            this.txtMname.Validating += new System.ComponentModel.CancelEventHandler(this.txtMname_Validating);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label5.ForeColor = System.Drawing.SystemColors.Window;
            this.label5.Location = new System.Drawing.Point(42, 214);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(199, 17);
            this.label5.TabIndex = 34;
            this.label5.Text = "Middle Name (If none, type N/A)";
            // 
            // txtFname
            // 
            this.txtFname.Location = new System.Drawing.Point(46, 176);
            this.txtFname.Name = "txtFname";
            this.txtFname.Size = new System.Drawing.Size(189, 23);
            this.txtFname.TabIndex = 33;
            this.txtFname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFname_KeyPress);
            this.txtFname.Validating += new System.ComponentModel.CancelEventHandler(this.txtFname_Validating);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.ForeColor = System.Drawing.SystemColors.Window;
            this.label4.Location = new System.Drawing.Point(43, 156);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 17);
            this.label4.TabIndex = 32;
            this.label4.Text = "First Name";
            // 
            // txtLname
            // 
            this.txtLname.Location = new System.Drawing.Point(46, 119);
            this.txtLname.Name = "txtLname";
            this.txtLname.Size = new System.Drawing.Size(189, 23);
            this.txtLname.TabIndex = 31;
            this.txtLname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLname_KeyPress);
            this.txtLname.Validating += new System.ComponentModel.CancelEventHandler(this.txtLname_Validating);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.ForeColor = System.Drawing.SystemColors.Window;
            this.label3.Location = new System.Drawing.Point(46, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(633, 21);
            this.label3.TabIndex = 30;
            this.label3.Text = "_________________________________________________________________________________" +
    "________";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.ForeColor = System.Drawing.SystemColors.Window;
            this.label2.Location = new System.Drawing.Point(43, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 17);
            this.label2.TabIndex = 29;
            this.label2.Text = "Last Name";
            // 
            // cmbSkill3
            // 
            this.cmbSkill3.FormattingEnabled = true;
            this.cmbSkill3.Items.AddRange(new object[] {
            "Time management",
            "Effective communication",
            "Emotional intelligence",
            "Conflict management",
            "Teamwork skills",
            "Stress management",
            "Problem-solving",
            "Productivity & organization",
            "Critical thinking",
            "Attention to detail",
            "Adaptability",
            "Data analysis",
            "Web analytics ",
            "SEO/SEM",
            "HTML & CSS",
            "Wordpress",
            "Email marketing",
            "Web scraping",
            "CRO and A/B Testing",
            "Data visualization & pattern-finding through critical thinking",
            "Search Engine and Keyword Optimization",
            "Project/campaign management",
            "Social media and mobile marketing ",
            "Paid social media advertisements",
            "B2B Marketing",
            "The 4 P-s of Marketing",
            "Consumer Behavior Drivers",
            "Brand management",
            "Creativity",
            "Copywriting",
            "Storytelling",
            "Sales",
            "CMS Tools",
            "Six Sigma techniques",
            "The McKinsey 7s Framework",
            "Porter’s Five Forces",
            "PESTEL ",
            "Emotional Intelligence",
            "Dealing with work-related stress",
            "Motivation",
            "Task delegation",
            "Technological savviness",
            "People management",
            "Business Development",
            "Strategic Management",
            "Negotiation ",
            "Planning",
            "Proposal writing",
            "Problem-solving",
            "Innovation",
            "Charisma",
            "Customer Relationship Management (CRM)",
            "Cold-calling",
            "Negotiation",
            "Public speaking",
            "Closing",
            "Lead generation",
            "Buyer-Responsive selling",
            "Buyer engagement",
            "Product knowledge",
            "Persuasion",
            "Effective communication and sociability",
            "Empathy",
            "Social media/digital communication",
            "Teamwork",
            "Time management",
            "Adobe Creative Suite: Illustrator, InDesign, Photoshop",
            "Dreamweaver",
            "Infographics",
            "HTML & CSS",
            "Photo editing ",
            "Typography: spacing, line height, layout, choosing fonts",
            "Storyboarding",
            "Targeting and marketing through visual communications",
            "Logo creation",
            "Digital printing",
            "Integration of visual communication in social media platforms",
            "Creativity",
            "Attention to detail & aesthetics",
            "Interactive media design",
            "Color sense & theory",
            "Ad design",
            "Active listening",
            "Microsoft Office Pack: Word, Excel, Access, Publisher, Outlook, Powerpoint",
            "Filing and paper management",
            "Data entry",
            "Bookkeeping through Excel or TurboTax",
            "Research and data analysis",
            "Basic knowledge of user interface communication",
            "Technical writing",
            "Cloud networking and file sharing ",
            "Microsoft Excel (Advanced)",
            "Enterprise Resource Planning ",
            "Big Data Analysis & SQL",
            "Know Your Customers (KYC)",
            "Cognos Analytics (IBM)",
            "Visual Basic",
            "Accounting Software",
            "Revenue recognition",
            "Anti Money Laundering",
            "Clear communication",
            "General business knowledge",
            "Numerical competence",
            "Accuracy",
            "Attention to detail",
            "Updated curriculum knowledge",
            "Research & Data analysis",
            "Communication",
            "Educational platforms (software like Elearn)",
            "Stress management",
            "Technological & digital literacy",
            "Patience",
            "Critical thinking",
            "Enthusiasm",
            "Motivation",
            "HTML/CSS",
            "CSS preprocessors",
            "Javascript",
            "Wordpress",
            "Graphic User Interfaces (GUI)",
            "Git/Version control (Github, gitlab)",
            "Search Engine Optimization (SEO)",
            "Application Programming Interface (API)",
            "Adobe Photoshop, InDesign",
            "Content Management Systems (CMS)",
            "Testing/Debugging",
            "Responsive design principles",
            "SQL (a must) and Hive (optional)",
            "Programming language (R, Python, Scala, Matlab)",
            "STATA, SPSS, SAS ",
            "Data Mapping",
            "Entity Relationship Diagrams",
            "Wireframes",
            "Big Data tools ",
            "Microsoft Visio",
            "Agile Business Analysis",
            "Machine learning ",
            "System Context Diagrams",
            "Business Process Modeling",
            "Technical and non-technical communication",
            "Mathematics",
            "CPR",
            "Patient care and assistance",
            "Paperwork/record-keeping abilities",
            "Compassion",
            "Advanced Cardiac Life Support (ACLS)",
            "Telemetry",
            "Attention to detail",
            "Physical endurance ",
            "Acute care",
            "Infection control",
            "Surgery preparation"});
            this.cmbSkill3.Location = new System.Drawing.Point(486, 531);
            this.cmbSkill3.Name = "cmbSkill3";
            this.cmbSkill3.Size = new System.Drawing.Size(189, 23);
            this.cmbSkill3.TabIndex = 76;
            this.cmbSkill3.Validating += new System.ComponentModel.CancelEventHandler(this.cmbSkill3_Validating);
            // 
            // cmbSkill2
            // 
            this.cmbSkill2.FormattingEnabled = true;
            this.cmbSkill2.Items.AddRange(new object[] {
            "Time management",
            "Effective communication",
            "Emotional intelligence",
            "Conflict management",
            "Teamwork skills",
            "Stress management",
            "Problem-solving",
            "Productivity & organization",
            "Critical thinking",
            "Attention to detail",
            "Adaptability",
            "Data analysis",
            "Web analytics ",
            "SEO/SEM",
            "HTML & CSS",
            "Wordpress",
            "Email marketing",
            "Web scraping",
            "CRO and A/B Testing",
            "Data visualization & pattern-finding through critical thinking",
            "Search Engine and Keyword Optimization",
            "Project/campaign management",
            "Social media and mobile marketing ",
            "Paid social media advertisements",
            "B2B Marketing",
            "The 4 P-s of Marketing",
            "Consumer Behavior Drivers",
            "Brand management",
            "Creativity",
            "Copywriting",
            "Storytelling",
            "Sales",
            "CMS Tools",
            "Six Sigma techniques",
            "The McKinsey 7s Framework",
            "Porter’s Five Forces",
            "PESTEL ",
            "Emotional Intelligence",
            "Dealing with work-related stress",
            "Motivation",
            "Task delegation",
            "Technological savviness",
            "People management",
            "Business Development",
            "Strategic Management",
            "Negotiation ",
            "Planning",
            "Proposal writing",
            "Problem-solving",
            "Innovation",
            "Charisma",
            "Customer Relationship Management (CRM)",
            "Cold-calling",
            "Negotiation",
            "Public speaking",
            "Closing",
            "Lead generation",
            "Buyer-Responsive selling",
            "Buyer engagement",
            "Product knowledge",
            "Persuasion",
            "Effective communication and sociability",
            "Empathy",
            "Social media/digital communication",
            "Teamwork",
            "Time management",
            "Adobe Creative Suite: Illustrator, InDesign, Photoshop",
            "Dreamweaver",
            "Infographics",
            "HTML & CSS",
            "Photo editing ",
            "Typography: spacing, line height, layout, choosing fonts",
            "Storyboarding",
            "Targeting and marketing through visual communications",
            "Logo creation",
            "Digital printing",
            "Integration of visual communication in social media platforms",
            "Creativity",
            "Attention to detail & aesthetics",
            "Interactive media design",
            "Color sense & theory",
            "Ad design",
            "Active listening",
            "Microsoft Office Pack: Word, Excel, Access, Publisher, Outlook, Powerpoint",
            "Filing and paper management",
            "Data entry",
            "Bookkeeping through Excel or TurboTax",
            "Research and data analysis",
            "Basic knowledge of user interface communication",
            "Technical writing",
            "Cloud networking and file sharing ",
            "Microsoft Excel (Advanced)",
            "Enterprise Resource Planning ",
            "Big Data Analysis & SQL",
            "Know Your Customers (KYC)",
            "Cognos Analytics (IBM)",
            "Visual Basic",
            "Accounting Software",
            "Revenue recognition",
            "Anti Money Laundering",
            "Clear communication",
            "General business knowledge",
            "Numerical competence",
            "Accuracy",
            "Attention to detail",
            "Updated curriculum knowledge",
            "Research & Data analysis",
            "Communication",
            "Educational platforms (software like Elearn)",
            "Stress management",
            "Technological & digital literacy",
            "Patience",
            "Critical thinking",
            "Enthusiasm",
            "Motivation",
            "HTML/CSS",
            "CSS preprocessors",
            "Javascript",
            "Wordpress",
            "Graphic User Interfaces (GUI)",
            "Git/Version control (Github, gitlab)",
            "Search Engine Optimization (SEO)",
            "Application Programming Interface (API)",
            "Adobe Photoshop, InDesign",
            "Content Management Systems (CMS)",
            "Testing/Debugging",
            "Responsive design principles",
            "SQL (a must) and Hive (optional)",
            "Programming language (R, Python, Scala, Matlab)",
            "STATA, SPSS, SAS ",
            "Data Mapping",
            "Entity Relationship Diagrams",
            "Wireframes",
            "Big Data tools ",
            "Microsoft Visio",
            "Agile Business Analysis",
            "Machine learning ",
            "System Context Diagrams",
            "Business Process Modeling",
            "Technical and non-technical communication",
            "Mathematics",
            "CPR",
            "Patient care and assistance",
            "Paperwork/record-keeping abilities",
            "Compassion",
            "Advanced Cardiac Life Support (ACLS)",
            "Telemetry",
            "Attention to detail",
            "Physical endurance ",
            "Acute care",
            "Infection control",
            "Surgery preparation"});
            this.cmbSkill2.Location = new System.Drawing.Point(486, 471);
            this.cmbSkill2.Name = "cmbSkill2";
            this.cmbSkill2.Size = new System.Drawing.Size(189, 23);
            this.cmbSkill2.TabIndex = 75;
            this.cmbSkill2.Validating += new System.ComponentModel.CancelEventHandler(this.cmbSkill2_Validating);
            // 
            // cmbSkill1
            // 
            this.cmbSkill1.FormattingEnabled = true;
            this.cmbSkill1.Items.AddRange(new object[] {
            "Time management",
            "Effective communication",
            "Emotional intelligence",
            "Conflict management",
            "Teamwork skills",
            "Stress management",
            "Problem-solving",
            "Productivity & organization",
            "Critical thinking",
            "Attention to detail",
            "Adaptability",
            "Data analysis",
            "Web analytics ",
            "SEO/SEM",
            "HTML & CSS",
            "Wordpress",
            "Email marketing",
            "Web scraping",
            "CRO and A/B Testing",
            "Data visualization & pattern-finding through critical thinking",
            "Search Engine and Keyword Optimization",
            "Project/campaign management",
            "Social media and mobile marketing ",
            "Paid social media advertisements",
            "B2B Marketing",
            "The 4 P-s of Marketing",
            "Consumer Behavior Drivers",
            "Brand management",
            "Creativity",
            "Copywriting",
            "Storytelling",
            "Sales",
            "CMS Tools",
            "Six Sigma techniques",
            "The McKinsey 7s Framework",
            "Porter’s Five Forces",
            "PESTEL ",
            "Emotional Intelligence",
            "Dealing with work-related stress",
            "Motivation",
            "Task delegation",
            "Technological savviness",
            "People management",
            "Business Development",
            "Strategic Management",
            "Negotiation ",
            "Planning",
            "Proposal writing",
            "Problem-solving",
            "Innovation",
            "Charisma",
            "Customer Relationship Management (CRM)",
            "Cold-calling",
            "Negotiation",
            "Public speaking",
            "Closing",
            "Lead generation",
            "Buyer-Responsive selling",
            "Buyer engagement",
            "Product knowledge",
            "Persuasion",
            "Effective communication and sociability",
            "Empathy",
            "Social media/digital communication",
            "Teamwork",
            "Time management",
            "Adobe Creative Suite: Illustrator, InDesign, Photoshop",
            "Dreamweaver",
            "Infographics",
            "HTML & CSS",
            "Photo editing ",
            "Typography: spacing, line height, layout, choosing fonts",
            "Storyboarding",
            "Targeting and marketing through visual communications",
            "Logo creation",
            "Digital printing",
            "Integration of visual communication in social media platforms",
            "Creativity",
            "Attention to detail & aesthetics",
            "Interactive media design",
            "Color sense & theory",
            "Ad design",
            "Active listening",
            "Microsoft Office Pack: Word, Excel, Access, Publisher, Outlook, Powerpoint",
            "Filing and paper management",
            "Data entry",
            "Bookkeeping through Excel or TurboTax",
            "Research and data analysis",
            "Basic knowledge of user interface communication",
            "Technical writing",
            "Cloud networking and file sharing ",
            "Microsoft Excel (Advanced)",
            "Enterprise Resource Planning ",
            "Big Data Analysis & SQL",
            "Know Your Customers (KYC)",
            "Cognos Analytics (IBM)",
            "Visual Basic",
            "Accounting Software",
            "Revenue recognition",
            "Anti Money Laundering",
            "Clear communication",
            "General business knowledge",
            "Numerical competence",
            "Accuracy",
            "Attention to detail",
            "Updated curriculum knowledge",
            "Research & Data analysis",
            "Communication",
            "Educational platforms (software like Elearn)",
            "Stress management",
            "Technological & digital literacy",
            "Patience",
            "Critical thinking",
            "Enthusiasm",
            "Motivation",
            "HTML/CSS",
            "CSS preprocessors",
            "Javascript",
            "Wordpress",
            "Graphic User Interfaces (GUI)",
            "Git/Version control (Github, gitlab)",
            "Search Engine Optimization (SEO)",
            "Application Programming Interface (API)",
            "Adobe Photoshop, InDesign",
            "Content Management Systems (CMS)",
            "Testing/Debugging",
            "Responsive design principles",
            "SQL (a must) and Hive (optional)",
            "Programming language (R, Python, Scala, Matlab)",
            "STATA, SPSS, SAS ",
            "Data Mapping",
            "Entity Relationship Diagrams",
            "Wireframes",
            "Big Data tools ",
            "Microsoft Visio",
            "Agile Business Analysis",
            "Machine learning ",
            "System Context Diagrams",
            "Business Process Modeling",
            "Technical and non-technical communication",
            "Mathematics",
            "CPR",
            "Patient care and assistance",
            "Paperwork/record-keeping abilities",
            "Compassion",
            "Advanced Cardiac Life Support (ACLS)",
            "Telemetry",
            "Attention to detail",
            "Physical endurance ",
            "Acute care",
            "Infection control",
            "Surgery preparation"});
            this.cmbSkill1.Location = new System.Drawing.Point(486, 414);
            this.cmbSkill1.Name = "cmbSkill1";
            this.cmbSkill1.Size = new System.Drawing.Size(189, 23);
            this.cmbSkill1.TabIndex = 74;
            this.cmbSkill1.Validating += new System.ComponentModel.CancelEventHandler(this.cmbSkill1_Validating);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label25.ForeColor = System.Drawing.SystemColors.Window;
            this.label25.Location = new System.Drawing.Point(485, 342);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(136, 21);
            this.label25.TabIndex = 72;
            this.label25.Text = "3. Skills / Talents";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label26.ForeColor = System.Drawing.SystemColors.Window;
            this.label26.Location = new System.Drawing.Point(485, 357);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(199, 21);
            this.label26.TabIndex = 73;
            this.label26.Text = "___________________________";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label24.ForeColor = System.Drawing.SystemColors.Window;
            this.label24.Location = new System.Drawing.Point(486, 511);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(47, 17);
            this.label24.TabIndex = 71;
            this.label24.Text = "Skills 3";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label23.ForeColor = System.Drawing.SystemColors.Window;
            this.label23.Location = new System.Drawing.Point(486, 451);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(47, 17);
            this.label23.TabIndex = 70;
            this.label23.Text = "Skills 2";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label22.ForeColor = System.Drawing.SystemColors.Window;
            this.label22.Location = new System.Drawing.Point(486, 394);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(47, 17);
            this.label22.TabIndex = 69;
            this.label22.Text = "Skills 1";
            // 
            // txtFatherNum
            // 
            this.txtFatherNum.Location = new System.Drawing.Point(259, 531);
            this.txtFatherNum.Name = "txtFatherNum";
            this.txtFatherNum.Size = new System.Drawing.Size(189, 23);
            this.txtFatherNum.TabIndex = 68;
            this.txtFatherNum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFatherNum_KeyPress);
            this.txtFatherNum.Validating += new System.ComponentModel.CancelEventHandler(this.txtFatherNum_Validating);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label19.ForeColor = System.Drawing.SystemColors.Window;
            this.label19.Location = new System.Drawing.Point(256, 511);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(104, 17);
            this.label19.TabIndex = 67;
            this.label19.Text = "Contact Number";
            // 
            // txtFatherOccupation
            // 
            this.txtFatherOccupation.Location = new System.Drawing.Point(259, 471);
            this.txtFatherOccupation.Name = "txtFatherOccupation";
            this.txtFatherOccupation.Size = new System.Drawing.Size(189, 23);
            this.txtFatherOccupation.TabIndex = 66;
            this.txtFatherOccupation.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFatherOccupation_KeyPress);
            this.txtFatherOccupation.Validating += new System.ComponentModel.CancelEventHandler(this.txtFatherOccupation_Validating);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label20.ForeColor = System.Drawing.SystemColors.Window;
            this.label20.Location = new System.Drawing.Point(256, 451);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(74, 17);
            this.label20.TabIndex = 65;
            this.label20.Text = "Occupation";
            // 
            // txtFatherName
            // 
            this.txtFatherName.Location = new System.Drawing.Point(259, 414);
            this.txtFatherName.Name = "txtFatherName";
            this.txtFatherName.Size = new System.Drawing.Size(189, 23);
            this.txtFatherName.TabIndex = 64;
            this.txtFatherName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFatherName_KeyPress);
            this.txtFatherName.Validating += new System.ComponentModel.CancelEventHandler(this.txtFatherName_Validating);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label21.ForeColor = System.Drawing.SystemColors.Window;
            this.label21.Location = new System.Drawing.Point(256, 394);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(92, 17);
            this.label21.TabIndex = 63;
            this.label21.Text = "Father\'s Name";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label14.ForeColor = System.Drawing.SystemColors.Window;
            this.label14.Location = new System.Drawing.Point(46, 342);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(180, 21);
            this.label14.TabIndex = 55;
            this.label14.Text = "2. Parents Information";
            // 
            // txtMotherNum
            // 
            this.txtMotherNum.Location = new System.Drawing.Point(46, 531);
            this.txtMotherNum.Name = "txtMotherNum";
            this.txtMotherNum.Size = new System.Drawing.Size(189, 23);
            this.txtMotherNum.TabIndex = 62;
            this.txtMotherNum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMotherNum_KeyPress);
            this.txtMotherNum.Validating += new System.ComponentModel.CancelEventHandler(this.txtMotherNum_Validating);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label15.ForeColor = System.Drawing.SystemColors.Window;
            this.label15.Location = new System.Drawing.Point(43, 511);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(104, 17);
            this.label15.TabIndex = 61;
            this.label15.Text = "Contact Number";
            // 
            // txtMotherOccupation
            // 
            this.txtMotherOccupation.Location = new System.Drawing.Point(46, 471);
            this.txtMotherOccupation.Name = "txtMotherOccupation";
            this.txtMotherOccupation.Size = new System.Drawing.Size(189, 23);
            this.txtMotherOccupation.TabIndex = 60;
            this.txtMotherOccupation.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMotherOccupation_KeyPress);
            this.txtMotherOccupation.Validating += new System.ComponentModel.CancelEventHandler(this.txtMotherOccupation_Validating);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label16.ForeColor = System.Drawing.SystemColors.Window;
            this.label16.Location = new System.Drawing.Point(43, 449);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(74, 17);
            this.label16.TabIndex = 59;
            this.label16.Text = "Occupation";
            // 
            // txtMotherName
            // 
            this.txtMotherName.Location = new System.Drawing.Point(46, 414);
            this.txtMotherName.Name = "txtMotherName";
            this.txtMotherName.Size = new System.Drawing.Size(189, 23);
            this.txtMotherName.TabIndex = 58;
            this.txtMotherName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMotherName_KeyPress);
            this.txtMotherName.Validating += new System.ComponentModel.CancelEventHandler(this.txtMotherName_Validating);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label17.ForeColor = System.Drawing.SystemColors.Window;
            this.label17.Location = new System.Drawing.Point(46, 357);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(388, 21);
            this.label17.TabIndex = 57;
            this.label17.Text = "______________________________________________________";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label18.ForeColor = System.Drawing.SystemColors.Window;
            this.label18.Location = new System.Drawing.Point(43, 394);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(99, 17);
            this.label18.TabIndex = 56;
            this.label18.Text = "Mother\'s Name";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label30.ForeColor = System.Drawing.SystemColors.Window;
            this.label30.Location = new System.Drawing.Point(981, 119);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(80, 17);
            this.label30.TabIndex = 84;
            this.label30.Text = "F-138 (Card)";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label29.ForeColor = System.Drawing.SystemColors.Window;
            this.label29.Location = new System.Drawing.Point(801, 119);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(48, 17);
            this.label29.TabIndex = 83;
            this.label29.Text = "1x1 Pic";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label27.ForeColor = System.Drawing.SystemColors.Window;
            this.label27.Location = new System.Drawing.Point(714, 47);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(114, 21);
            this.label27.TabIndex = 81;
            this.label27.Text = "4. Documents";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label28.ForeColor = System.Drawing.SystemColors.Window;
            this.label28.Location = new System.Drawing.Point(714, 62);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(416, 21);
            this.label28.TabIndex = 82;
            this.label28.Text = "__________________________________________________________";
            // 
            // btnUpload1
            // 
            this.btnUpload1.Location = new System.Drawing.Point(978, 273);
            this.btnUpload1.Name = "btnUpload1";
            this.btnUpload1.Size = new System.Drawing.Size(75, 23);
            this.btnUpload1.TabIndex = 80;
            this.btnUpload1.Text = "Upload";
            this.btnUpload1.UseVisualStyleBackColor = true;
            this.btnUpload1.Click += new System.EventHandler(this.btnUpload1_Click);
            // 
            // picImage1
            // 
            this.picImage1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.picImage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picImage1.Location = new System.Drawing.Point(953, 142);
            this.picImage1.Name = "picImage1";
            this.picImage1.Size = new System.Drawing.Size(125, 125);
            this.picImage1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picImage1.TabIndex = 79;
            this.picImage1.TabStop = false;
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(789, 271);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(75, 23);
            this.btnUpload.TabIndex = 78;
            this.btnUpload.Text = "Upload";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // picImage
            // 
            this.picImage.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.picImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picImage.Location = new System.Drawing.Point(764, 142);
            this.picImage.Name = "picImage";
            this.picImage.Size = new System.Drawing.Size(125, 125);
            this.picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picImage.TabIndex = 77;
            this.picImage.TabStop = false;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(876, 552);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(94, 48);
            this.btnClear.TabIndex = 91;
            this.btnClear.Text = "Clear Text";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label32.ForeColor = System.Drawing.SystemColors.Window;
            this.label32.Location = new System.Drawing.Point(987, 331);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(57, 17);
            this.label32.TabIndex = 90;
            this.label32.Text = "Diploma";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label31.ForeColor = System.Drawing.SystemColors.Window;
            this.label31.Location = new System.Drawing.Point(780, 331);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(96, 17);
            this.label31.TabIndex = 89;
            this.label31.Text = "Birth Certificate";
            // 
            // btnUpload3
            // 
            this.btnUpload3.Location = new System.Drawing.Point(980, 488);
            this.btnUpload3.Name = "btnUpload3";
            this.btnUpload3.Size = new System.Drawing.Size(75, 23);
            this.btnUpload3.TabIndex = 88;
            this.btnUpload3.Text = "Upload";
            this.btnUpload3.UseVisualStyleBackColor = true;
            this.btnUpload3.Click += new System.EventHandler(this.btnUpload3_Click);
            // 
            // picImage3
            // 
            this.picImage3.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.picImage3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picImage3.Location = new System.Drawing.Point(953, 356);
            this.picImage3.Name = "picImage3";
            this.picImage3.Size = new System.Drawing.Size(125, 125);
            this.picImage3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picImage3.TabIndex = 87;
            this.picImage3.TabStop = false;
            // 
            // btnUpload2
            // 
            this.btnUpload2.Location = new System.Drawing.Point(791, 488);
            this.btnUpload2.Name = "btnUpload2";
            this.btnUpload2.Size = new System.Drawing.Size(75, 23);
            this.btnUpload2.TabIndex = 86;
            this.btnUpload2.Text = "Upload";
            this.btnUpload2.UseVisualStyleBackColor = true;
            this.btnUpload2.Click += new System.EventHandler(this.btnUpload2_Click);
            // 
            // picImage2
            // 
            this.picImage2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.picImage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picImage2.Location = new System.Drawing.Point(764, 356);
            this.picImage2.Name = "picImage2";
            this.picImage2.Size = new System.Drawing.Size(125, 125);
            this.picImage2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picImage2.TabIndex = 85;
            this.picImage2.TabStop = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.White;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnUpdate.Location = new System.Drawing.Point(638, 582);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(118, 48);
            this.btnUpdate.TabIndex = 92;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // Form1_1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(1178, 656);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.btnUpload3);
            this.Controls.Add(this.picImage3);
            this.Controls.Add(this.btnUpload2);
            this.Controls.Add(this.picImage2);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.btnUpload1);
            this.Controls.Add(this.picImage1);
            this.Controls.Add(this.btnUpload);
            this.Controls.Add(this.picImage);
            this.Controls.Add(this.cmbSkill3);
            this.Controls.Add(this.cmbSkill2);
            this.Controls.Add(this.cmbSkill1);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.txtFatherNum);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.txtFatherOccupation);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txtFatherName);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtMotherNum);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtMotherOccupation);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txtMotherName);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.txtContactNum);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.rbFemale);
            this.Controls.Add(this.rbMale);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.dtpBday);
            this.Controls.Add(this.numAge);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cmbYearLvl);
            this.Controls.Add(this.txtSnum);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtMname);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtFname);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtLname);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1_1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Student Data";
            this.Load += new System.EventHandler(this.Form1_1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImage1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImage3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImage2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label25;
        private Label label26;
        private Label label24;
        private Label label23;
        private Label label22;
        private Label label19;
        private Label label20;
        private Label label21;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label30;
        private Label label29;
        private Label label27;
        private Label label28;
        private Button btnUpload1;
        private Button btnUpload;
        private Button btnClear;
        private Label label32;
        private Label label31;
        private Button btnUpload3;
        private Button btnUpload2;
        private Button btnUpdate;
        private ErrorProvider errorProvider;
        public TextBox txtContactNum;
        public TextBox txtAddress;
        public RadioButton rbFemale;
        public RadioButton rbMale;
        public DateTimePicker dtpBday;
        public NumericUpDown numAge;
        public ComboBox cmbYearLvl;
        public TextBox txtSnum;
        public TextBox txtEmail;
        public TextBox txtMname;
        public TextBox txtFname;
        public TextBox txtLname;
        public ComboBox cmbSkill3;
        public ComboBox cmbSkill2;
        public ComboBox cmbSkill1;
        public TextBox txtFatherNum;
        public TextBox txtFatherOccupation;
        public TextBox txtFatherName;
        public TextBox txtMotherNum;
        public TextBox txtMotherOccupation;
        public TextBox txtMotherName;
        public PictureBox picImage1;
        public PictureBox picImage;
        public PictureBox picImage3;
        public PictureBox picImage2;
    }
}