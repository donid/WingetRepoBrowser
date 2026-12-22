namespace WingetRepoBrowser
{
	partial class NewDownloadsForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewDownloadsForm));
			layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
			progressBarControl1 = new DevExpress.XtraEditors.ProgressBarControl();
			simpleButtonCancel = new DevExpress.XtraEditors.SimpleButton();
			memoEdit1 = new DevExpress.XtraEditors.MemoEdit();
			simpleButtonDownload = new DevExpress.XtraEditors.SimpleButton();
			gridControl1 = new DevExpress.XtraGrid.GridControl();
			gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
			ColName = new DevExpress.XtraGrid.Columns.GridColumn();
			colVersion = new DevExpress.XtraGrid.Columns.GridColumn();
			colId = new DevExpress.XtraGrid.Columns.GridColumn();
			Root = new DevExpress.XtraLayout.LayoutControlGroup();
			layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
			layoutControlItemDownload = new DevExpress.XtraLayout.LayoutControlItem();
			layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
			splitterItem1 = new DevExpress.XtraLayout.SplitterItem();
			layoutControlItemCancel = new DevExpress.XtraLayout.LayoutControlItem();
			layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
			backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
			layoutControl1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)progressBarControl1.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)memoEdit1.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
			((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
			((System.ComponentModel.ISupportInitialize)Root).BeginInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItemDownload).BeginInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
			((System.ComponentModel.ISupportInitialize)splitterItem1).BeginInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItemCancel).BeginInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
			SuspendLayout();
			// 
			// layoutControl1
			// 
			layoutControl1.Controls.Add(progressBarControl1);
			layoutControl1.Controls.Add(simpleButtonCancel);
			layoutControl1.Controls.Add(memoEdit1);
			layoutControl1.Controls.Add(simpleButtonDownload);
			layoutControl1.Controls.Add(gridControl1);
			layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			layoutControl1.Location = new System.Drawing.Point(0, 0);
			layoutControl1.Name = "layoutControl1";
			layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(4676, 600, 650, 400);
			layoutControl1.Root = Root;
			layoutControl1.Size = new System.Drawing.Size(580, 476);
			layoutControl1.TabIndex = 0;
			layoutControl1.Text = "layoutControl1";
			// 
			// progressBarControl1
			// 
			progressBarControl1.Location = new System.Drawing.Point(12, 256);
			progressBarControl1.Name = "progressBarControl1";
			progressBarControl1.Properties.ShowTitle = true;
			progressBarControl1.Size = new System.Drawing.Size(556, 16);
			progressBarControl1.StyleController = layoutControl1;
			progressBarControl1.TabIndex = 8;
			// 
			// simpleButtonCancel
			// 
			simpleButtonCancel.Location = new System.Drawing.Point(292, 230);
			simpleButtonCancel.Name = "simpleButtonCancel";
			simpleButtonCancel.Size = new System.Drawing.Size(276, 22);
			simpleButtonCancel.StyleController = layoutControl1;
			simpleButtonCancel.TabIndex = 7;
			simpleButtonCancel.Text = "Cancel";
			simpleButtonCancel.Click += simpleButtonCancel_Click;
			// 
			// memoEdit1
			// 
			memoEdit1.Location = new System.Drawing.Point(12, 292);
			memoEdit1.Name = "memoEdit1";
			memoEdit1.Size = new System.Drawing.Size(556, 172);
			memoEdit1.StyleController = layoutControl1;
			memoEdit1.TabIndex = 6;
			// 
			// simpleButtonDownload
			// 
			simpleButtonDownload.Location = new System.Drawing.Point(12, 230);
			simpleButtonDownload.Name = "simpleButtonDownload";
			simpleButtonDownload.Size = new System.Drawing.Size(276, 22);
			simpleButtonDownload.StyleController = layoutControl1;
			simpleButtonDownload.TabIndex = 5;
			simpleButtonDownload.Text = "Download";
			simpleButtonDownload.Click += simpleButtonDownload_Click;
			// 
			// gridControl1
			// 
			gridControl1.Location = new System.Drawing.Point(12, 12);
			gridControl1.MainView = gridView1;
			gridControl1.Name = "gridControl1";
			gridControl1.Size = new System.Drawing.Size(556, 209);
			gridControl1.TabIndex = 4;
			gridControl1.UseEmbeddedNavigator = true;
			gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
			// 
			// gridView1
			// 
			gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { ColName, colVersion, colId });
			gridView1.GridControl = gridControl1;
			gridView1.Name = "gridView1";
			gridView1.OptionsSelection.MultiSelect = true;
			gridView1.OptionsView.ShowGroupPanel = false;
			// 
			// ColName
			// 
			ColName.FieldName = "PackageName";
			ColName.Name = "ColName";
			ColName.Visible = true;
			ColName.VisibleIndex = 0;
			ColName.Width = 198;
			// 
			// colVersion
			// 
			colVersion.FieldName = "PackageVersion";
			colVersion.Name = "colVersion";
			colVersion.Visible = true;
			colVersion.VisibleIndex = 1;
			colVersion.Width = 129;
			// 
			// colId
			// 
			colId.FieldName = "PackageIdentifier";
			colId.Name = "colId";
			colId.Visible = true;
			colId.VisibleIndex = 2;
			colId.Width = 131;
			// 
			// Root
			// 
			Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
			Root.GroupBordersVisible = false;
			Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItemDownload, layoutControlItem3, splitterItem1, layoutControlItemCancel, layoutControlItem2 });
			Root.Name = "Root";
			Root.Size = new System.Drawing.Size(580, 476);
			Root.TextVisible = false;
			// 
			// layoutControlItem1
			// 
			layoutControlItem1.Control = gridControl1;
			layoutControlItem1.Location = new System.Drawing.Point(0, 0);
			layoutControlItem1.Name = "layoutControlItem1";
			layoutControlItem1.Size = new System.Drawing.Size(560, 213);
			layoutControlItem1.TextVisible = false;
			// 
			// layoutControlItemDownload
			// 
			layoutControlItemDownload.Control = simpleButtonDownload;
			layoutControlItemDownload.Location = new System.Drawing.Point(0, 218);
			layoutControlItemDownload.Name = "layoutControlItemDownload";
			layoutControlItemDownload.Size = new System.Drawing.Size(280, 26);
			layoutControlItemDownload.TextVisible = false;
			// 
			// layoutControlItem3
			// 
			layoutControlItem3.Control = memoEdit1;
			layoutControlItem3.Location = new System.Drawing.Point(0, 264);
			layoutControlItem3.Name = "layoutControlItem3";
			layoutControlItem3.Size = new System.Drawing.Size(560, 192);
			layoutControlItem3.Text = "Log";
			layoutControlItem3.TextLocation = DevExpress.Utils.Locations.Top;
			layoutControlItem3.TextSize = new System.Drawing.Size(17, 13);
			// 
			// splitterItem1
			// 
			splitterItem1.Location = new System.Drawing.Point(0, 213);
			splitterItem1.Name = "splitterItem1";
			splitterItem1.Size = new System.Drawing.Size(560, 5);
			// 
			// layoutControlItemCancel
			// 
			layoutControlItemCancel.Control = simpleButtonCancel;
			layoutControlItemCancel.Location = new System.Drawing.Point(280, 218);
			layoutControlItemCancel.Name = "layoutControlItemCancel";
			layoutControlItemCancel.Size = new System.Drawing.Size(280, 26);
			layoutControlItemCancel.TextVisible = false;
			layoutControlItemCancel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
			// 
			// layoutControlItem2
			// 
			layoutControlItem2.Control = progressBarControl1;
			layoutControlItem2.Location = new System.Drawing.Point(0, 244);
			layoutControlItem2.Name = "layoutControlItem2";
			layoutControlItem2.Size = new System.Drawing.Size(560, 20);
			layoutControlItem2.TextVisible = false;
			// 
			// backgroundWorker1
			// 
			backgroundWorker1.WorkerReportsProgress = true;
			backgroundWorker1.WorkerSupportsCancellation = true;
			backgroundWorker1.DoWork += backgroundWorker1_DoWork;
			backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;
			backgroundWorker1.RunWorkerCompleted += backgroundWorker1_RunWorkerCompleted;
			// 
			// NewDownloadsForm
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			ClientSize = new System.Drawing.Size(580, 476);
			Controls.Add(layoutControl1);
			IconOptions.Icon = (System.Drawing.Icon)resources.GetObject("NewDownloadsForm.IconOptions.Icon");
			Name = "NewDownloadsForm";
			Text = "WingetRepoBrowser New Downloads";
			FormClosing += NewDownloadsForm_FormClosing;
			((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
			layoutControl1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)progressBarControl1.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)memoEdit1.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
			((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
			((System.ComponentModel.ISupportInitialize)Root).EndInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItemDownload).EndInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
			((System.ComponentModel.ISupportInitialize)splitterItem1).EndInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItemCancel).EndInit();
			((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
			ResumeLayout(false);

		}

		#endregion

		private DevExpress.XtraLayout.LayoutControl layoutControl1;
		private DevExpress.XtraLayout.LayoutControlGroup Root;
		private DevExpress.XtraEditors.MemoEdit memoEdit1;
		private DevExpress.XtraEditors.SimpleButton simpleButtonDownload;
		private DevExpress.XtraGrid.GridControl gridControl1;
		private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
		private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
		private DevExpress.XtraLayout.LayoutControlItem layoutControlItemDownload;
		private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
		private DevExpress.XtraLayout.SplitterItem splitterItem1;
		private DevExpress.XtraGrid.Columns.GridColumn ColName;
		private DevExpress.XtraGrid.Columns.GridColumn colVersion;
		private DevExpress.XtraGrid.Columns.GridColumn colId;
		private System.ComponentModel.BackgroundWorker backgroundWorker1;
		private DevExpress.XtraEditors.SimpleButton simpleButtonCancel;
		private DevExpress.XtraLayout.LayoutControlItem layoutControlItemCancel;
        private DevExpress.XtraEditors.ProgressBarControl progressBarControl1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
    }
}