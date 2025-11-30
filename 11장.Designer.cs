namespace _9장장
{
    partial class _11장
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
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "대한민국",
            "서울",
            "아시아",
            "5천만명",
            "082"}, 1);
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem(new string[] {
            "미국",
            "워싱턴",
            "아메리카",
            "3.4억명",
            "07"}, 2);
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem(new string[] {
            "프랑스",
            "파리",
            "유럽",
            "2.0억명",
            "033"}, 3);
            System.Windows.Forms.ListViewItem listViewItem4 = new System.Windows.Forms.ListViewItem(new string[] {
            "이집트",
            "카이로",
            "아메리카",
            "1.8억명",
            "047"}, 6);
            System.Windows.Forms.ListViewItem listViewItem5 = new System.Windows.Forms.ListViewItem(new string[] {
            "호주",
            "멜브론",
            "오세아니아",
            "0.3억명",
            "061"}, 0);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(_11장));
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("바탕화면");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("다운로드");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("C\\");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("D\\");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("내 컴퓨터", 22, 40, new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4});
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
            this.imageList3 = new System.Windows.Forms.ImageList(this.components);
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.listView1.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3,
            listViewItem4,
            listViewItem5});
            this.listView1.LargeImageList = this.imageList3;
            this.listView1.Location = new System.Drawing.Point(12, 62);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(427, 177);
            this.listView1.SmallImageList = this.imageList3;
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "국가명";
            this.columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "수도";
            this.columnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader2.Width = 80;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "지역";
            this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "인구";
            this.columnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "국가번호";
            this.columnHeader5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader5.Width = 80;
            // 
            // imageList3
            // 
            this.imageList3.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList3.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList3.ImageStream")));
            this.imageList3.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList3.Images.SetKeyName(0, "뉴질랜드.png");
            this.imageList3.Images.SetKeyName(1, "대한민국.png");
            this.imageList3.Images.SetKeyName(2, "미국.png");
            this.imageList3.Images.SetKeyName(3, "브라질.png");
            this.imageList3.Images.SetKeyName(4, "스위스.png");
            this.imageList3.Images.SetKeyName(5, "이집트.png");
            this.imageList3.Images.SetKeyName(6, "캐나다.png");
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(12, 12);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(105, 19);
            this.radioButton1.TabIndex = 1;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "큰 아이콘 보기";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(123, 12);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(117, 19);
            this.radioButton2.TabIndex = 2;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "작은 아이콘 보기";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(246, 12);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(77, 19);
            this.radioButton3.TabIndex = 3;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "목록 보기";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(12, 37);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(77, 19);
            this.radioButton4.TabIndex = 4;
            this.radioButton4.TabStop = true;
            this.radioButton4.Text = "타일 보기";
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // radioButton5
            // 
            this.radioButton5.AutoSize = true;
            this.radioButton5.Location = new System.Drawing.Point(123, 37);
            this.radioButton5.Name = "radioButton5";
            this.radioButton5.Size = new System.Drawing.Size(89, 19);
            this.radioButton5.TabIndex = 5;
            this.radioButton5.TabStop = true;
            this.radioButton5.Text = "자세히 보기";
            this.radioButton5.UseVisualStyleBackColor = true;
            this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton5_CheckedChanged);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Actions_5847.ico");
            this.imageList1.Images.SetKeyName(1, "ActiveServerPage(asp)_11272.ico");
            this.imageList1.Images.SetKeyName(2, "AllLoadedTests_8546.ico");
            this.imageList1.Images.SetKeyName(3, "Assembly_6212.ico");
            this.imageList1.Images.SetKeyName(4, "Assembly-excluded_5817.ico");
            this.imageList1.Images.SetKeyName(5, "Association.ico");
            this.imageList1.Images.SetKeyName(6, "Association_12860.ico");
            this.imageList1.Images.SetKeyName(7, "AssociationEditor_5849.ico");
            this.imageList1.Images.SetKeyName(8, "BarSeries_12624.ico");
            this.imageList1.Images.SetKeyName(9, "Battery.ico");
            this.imageList1.Images.SetKeyName(10, "bios.ico");
            this.imageList1.Images.SetKeyName(11, "BorderElement_10699.ico");
            this.imageList1.Images.SetKeyName(12, "Branch_13220.ico");
            this.imageList1.Images.SetKeyName(13, "BrokenlinktoFile_431_24.ico");
            this.imageList1.Images.SetKeyName(14, "Bullets_11690.ico");
            this.imageList1.Images.SetKeyName(15, "CABProject_5818.ico");
            this.imageList1.Images.SetKeyName(16, "cctprojectnode_ID09.ico");
            this.imageList1.Images.SetKeyName(17, "CheckBox_669.ico");
            this.imageList1.Images.SetKeyName(18, "ClassIcon.ico");
            this.imageList1.Images.SetKeyName(19, "Clearallrequests_8816.ico");
            this.imageList1.Images.SetKeyName(20, "CloudStorageContainer.ico");
            this.imageList1.Images.SetKeyName(21, "CloudStorageContainerCollection.ico");
            this.imageList1.Images.SetKeyName(22, "ColorSelectionTool_202.ico");
            this.imageList1.Images.SetKeyName(23, "CompiledMSHelpFile_11556.ico");
            this.imageList1.Images.SetKeyName(24, "componentcategory.ico");
            this.imageList1.Images.SetKeyName(25, "ComponentDiagramFile_componentdiagram_13449.ico");
            this.imageList1.Images.SetKeyName(26, "computersystemproduct.ico");
            this.imageList1.Images.SetKeyName(27, "Conditions_5855.ico");
            this.imageList1.Images.SetKeyName(28, "Counter_5730.ico");
            this.imageList1.Images.SetKeyName(29, "CPPWMIEventProvider_7864.ico");
            this.imageList1.Images.SetKeyName(30, "CustomActions_6334.ico");
            this.imageList1.Images.SetKeyName(31, "CustomActionsEditor_5850.ico");
            this.imageList1.Images.SetKeyName(32, "DatabaseProject_7342.ico");
            this.imageList1.Images.SetKeyName(33, "DataGrid_674.ico");
            this.imageList1.Images.SetKeyName(34, "DataTable_8468.ico");
            this.imageList1.Images.SetKeyName(35, "DBSchema_12823.ico");
            this.imageList1.Images.SetKeyName(36, "DeadLetterMessages_5733.ico");
            this.imageList1.Images.SetKeyName(37, "Delegate_8339.ico");
            this.imageList1.Images.SetKeyName(38, "DeploymentDiagram(SubsystemMapper)_11298.ico");
            this.imageList1.Images.SetKeyName(39, "DGSL_file_type.ico");
            this.imageList1.Images.SetKeyName(40, "Diagram_8283.ico");
            this.imageList1.Images.SetKeyName(41, "DialogGroup_5846.ico");
            this.imageList1.Images.SetKeyName(42, "DisplayConfiguration.ico");
            this.imageList1.Images.SetKeyName(43, "dmaChannel.ico");
            this.imageList1.Images.SetKeyName(44, "DriverTestCancelledResult.ico");
            this.imageList1.Images.SetKeyName(45, "DriverTestPassingResult.ico");
            this.imageList1.Images.SetKeyName(46, "drivervxd.ico");
            this.imageList1.Images.SetKeyName(47, "Editdatasetwithdesigner_8449.ico");
            this.imageList1.Images.SetKeyName(48, "EllipseElement_10707.ico");
            this.imageList1.Images.SetKeyName(49, "Enumeration_8335.ico");
            this.imageList1.Images.SetKeyName(50, "Error_6206.ico");
            this.imageList1.Images.SetKeyName(51, "Error_grey_677_16x16.ico");
            this.imageList1.Images.SetKeyName(52, "Error_red.ico");
            this.imageList1.Images.SetKeyName(53, "Error_red_16x16_cyan.ico");
            this.imageList1.Images.SetKeyName(54, "EventLog_5735.ico");
            this.imageList1.Images.SetKeyName(55, "EventLogFailureAudit_5737.ico");
            this.imageList1.Images.SetKeyName(56, "EventLogSuccessAudit_5739.ico");
            this.imageList1.Images.SetKeyName(57, "Extend_13492.ico");
            this.imageList1.Images.SetKeyName(58, "ExtendedStoredProcedure_8284.ico");
            this.imageList1.Images.SetKeyName(59, "ExtensionManager_vsix_OSReg.ico");
            this.imageList1.Images.SetKeyName(60, "ExtensionManager_vsixproject.ico");
            this.imageList1.Images.SetKeyName(61, "FeatureNotAvailable_5734.ico");
            this.imageList1.Images.SetKeyName(62, "FeatureNotAvailable_5734_12x12_16x.ico");
            this.imageList1.Images.SetKeyName(63, "FeatureNotAvailable_5734_12x12_16x_cyan.ico");
            this.imageList1.Images.SetKeyName(64, "FeatureNotAvailable_5734_cyan.ico");
            this.imageList1.Images.SetKeyName(65, "FieldsHeader.ico");
            this.imageList1.Images.SetKeyName(66, "filedownload.ico");
            this.imageList1.Images.SetKeyName(67, "File-exclude_5820.ico");
            this.imageList1.Images.SetKeyName(68, "FileSystemEditor_5852.ico");
            this.imageList1.Images.SetKeyName(69, "FillTool_204.ico");
            this.imageList1.Images.SetKeyName(70, "Find_5650.ico");
            this.imageList1.Images.SetKeyName(71, "Flagthread_7317.ico");
            this.imageList1.Images.SetKeyName(72, "FloppyDrive.ico");
            this.imageList1.Images.SetKeyName(73, "Folder(special)_5843.ico");
            this.imageList1.Images.SetKeyName(74, "Folder(special-open)_5844.ico");
            this.imageList1.Images.SetKeyName(75, "Folder_6221.ico");
            this.imageList1.Images.SetKeyName(76, "Folder_6222.ico");
            this.imageList1.Images.SetKeyName(77, "Font_6007.ico");
            this.imageList1.Images.SetKeyName(78, "GenericVSEditor_9905.ico");
            this.imageList1.Images.SetKeyName(79, "GenericVSProject_9906.ico");
            this.imageList1.Images.SetKeyName(80, "GenericVSToolWindowRepresentation_9908.ico");
            this.imageList1.Images.SetKeyName(81, "GlobalApplicationClass(asax)_443.ico");
            this.imageList1.Images.SetKeyName(82, "GotoNextRow_289.ico");
            this.imageList1.Images.SetKeyName(83, "GoToSourceCode_6546.ico");
            this.imageList1.Images.SetKeyName(84, "GroupBy_284.ico");
            this.imageList1.Images.SetKeyName(85, "HardDrive_9462.ico");
            this.imageList1.Images.SetKeyName(86, "HiddenFolder_427.ico");
            this.imageList1.Images.SetKeyName(87, "HiddenFolder_428.ico");
            this.imageList1.Images.SetKeyName(88, "HTMLPage(HTM)_825.ico");
            this.imageList1.Images.SetKeyName(89, "Index_8287.ico");
            this.imageList1.Images.SetKeyName(90, "Information_blue_6227.ico");
            this.imageList1.Images.SetKeyName(91, "Information_blue_6227_16x16_cyan.ico");
            this.imageList1.Images.SetKeyName(92, "infrareddevice.ico");
            this.imageList1.Images.SetKeyName(93, "InputParameter_8288.ico");
            this.imageList1.Images.SetKeyName(94, "Instance_5746.ico");
            this.imageList1.Images.SetKeyName(95, "IntelliTrace.ico");
            this.imageList1.Images.SetKeyName(96, "Interface_612.ico");
            this.imageList1.Images.SetKeyName(97, "JournalMessages_5742.ico");
            this.imageList1.Images.SetKeyName(98, "KeyOutput_8167.ico");
            this.imageList1.Images.SetKeyName(99, "LaunchConditionsEditor_259.ico");
            this.imageList1.Images.SetKeyName(100, "LayerDiagramfile_layerdiagram_13450.ico");
            this.imageList1.Images.SetKeyName(101, "Library_6213.ico");
            this.imageList1.Images.SetKeyName(102, "LinkedServer_12789.ico");
            this.imageList1.Images.SetKeyName(103, "ListsofTests_8643.ico");
            this.imageList1.Images.SetKeyName(104, "ListView_687.ico");
            this.imageList1.Images.SetKeyName(105, "LOBSystemInstance.ico");
            this.imageList1.Images.SetKeyName(106, "LockControls_322.ico");
            this.imageList1.Images.SetKeyName(107, "logicalmemoryconfiguration.ico");
            this.imageList1.Images.SetKeyName(108, "Login_6031.ico");
            this.imageList1.Images.SetKeyName(109, "LoginScreen_7349.ico");
            this.imageList1.Images.SetKeyName(110, "MainMenuControl_688.ico");
            this.imageList1.Images.SetKeyName(111, "MasterPage_6478.ico");
            this.imageList1.Images.SetKeyName(112, "Measure.ico");
            this.imageList1.Images.SetKeyName(113, "memoryarray.ico");
            this.imageList1.Images.SetKeyName(114, "memorydevice.ico");
            this.imageList1.Images.SetKeyName(115, "MemoryWindow_6537.ico");
            this.imageList1.Images.SetKeyName(116, "MergeModule-exclude_5824.ico");
            this.imageList1.Images.SetKeyName(117, "MergeModuleReference_6335.ico");
            this.imageList1.Images.SetKeyName(118, "MergeModuleReference-excluded_6336.ico");
            this.imageList1.Images.SetKeyName(119, "Method_636.ico");
            this.imageList1.Images.SetKeyName(120, "MethodInstance.ico");
            this.imageList1.Images.SetKeyName(121, "ModelingProject_13455.ico");
            this.imageList1.Images.SetKeyName(122, "motherboarddevice.ico");
            this.imageList1.Images.SetKeyName(123, "MovePrevious_7195.ico");
            this.imageList1.Images.SetKeyName(124, "MSHelpCollectionDefinitionFile_11560.ico");
            this.imageList1.Images.SetKeyName(125, "MSNETFrameworkDependencies_9538.ico");
            this.imageList1.Images.SetKeyName(126, "MultipleOutput-exclude_5825.ico");
            this.imageList1.Images.SetKeyName(127, "NavigateBackwards_6270.ico");
            this.imageList1.Images.SetKeyName(128, "NavigateForward_6271.ico");
            this.imageList1.Images.SetKeyName(129, "NegativeAcknowledgementMessage_5745.ico");
            this.imageList1.Images.SetKeyName(130, "networkadapter.ico");
            this.imageList1.Images.SetKeyName(131, "networkadapterconfiguration.ico");
            this.imageList1.Images.SetKeyName(132, "NetworkMixnode_8709.ico");
            this.imageList1.Images.SetKeyName(133, "NewSolutionFolder_6289.ico");
            this.imageList1.Images.SetKeyName(134, "ODBCAttribute.ico");
            this.imageList1.Images.SetKeyName(135, "OneLevelUp_5834.ico");
            this.imageList1.Images.SetKeyName(136, "Open_6296.ico");
            this.imageList1.Images.SetKeyName(137, "OutputParameter_8289.ico");
            this.imageList1.Images.SetKeyName(138, "PageFile.ico");
            this.imageList1.Images.SetKeyName(139, "ParallelPort.ico");
            this.imageList1.Images.SetKeyName(140, "ParametersInfo_2423.ico");
            this.imageList1.Images.SetKeyName(141, "patchpackage.ico");
            this.imageList1.Images.SetKeyName(142, "PencilTool_206.ico");
            this.imageList1.Images.SetKeyName(143, "Permission_12796.ico");
            this.imageList1.Images.SetKeyName(144, "pnpentity.ico");
            this.imageList1.Images.SetKeyName(145, "PositiveAcknowledgementMessage_5748.ico");
            this.imageList1.Images.SetKeyName(146, "PotsModem.ico");
            this.imageList1.Images.SetKeyName(147, "PrepareProcess.ico");
            this.imageList1.Images.SetKeyName(148, "Print_11009.ico");
            this.imageList1.Images.SetKeyName(149, "PrivateQueue_5749.ico");
            this.imageList1.Images.SetKeyName(150, "Procedure_8937.ico");
            this.imageList1.Images.SetKeyName(151, "processes_5760.ico");
            this.imageList1.Images.SetKeyName(152, "Processor.ico");
            this.imageList1.Images.SetKeyName(153, "PropertyIcon.ico");
            this.imageList1.Images.SetKeyName(154, "PublicQueue_5750.ico");
            this.imageList1.Images.SetKeyName(155, "RegistryEditor_5838.ico");
            this.imageList1.Images.SetKeyName(156, "RegistryValueforBinaryType_5839.ico");
            this.imageList1.Images.SetKeyName(157, "RegistryValueforStringType_5840.ico");
            this.imageList1.Images.SetKeyName(158, "Relation_8467.ico");
            this.imageList1.Images.SetKeyName(159, "Reports-collapsed_12995.ico");
            this.imageList1.Images.SetKeyName(160, "ReturnValue_8291.ico");
            this.imageList1.Images.SetKeyName(161, "RolesNode_Valid_Closed.ico");
            this.imageList1.Images.SetKeyName(162, "Rules.ico");
            this.imageList1.Images.SetKeyName(163, "Save_6530.ico");
            this.imageList1.Images.SetKeyName(164, "ScriptFile_452.ico");
            this.imageList1.Images.SetKeyName(165, "scsicontroller.ico");
            this.imageList1.Images.SetKeyName(166, "SequenceDiagramFile_sequencediagram_13452.ico");
            this.imageList1.Images.SetKeyName(167, "Server_5720.ico");
            this.imageList1.Images.SetKeyName(168, "ServerProject.ico");
            this.imageList1.Images.SetKeyName(169, "ServicePause_5722.ico");
            this.imageList1.Images.SetKeyName(170, "Services_5724.ico");
            this.imageList1.Images.SetKeyName(171, "ServicesStop_5725.ico");
            this.imageList1.Images.SetKeyName(172, "ServiceStart_5723.ico");
            this.imageList1.Images.SetKeyName(173, "ServiceUnknown_5726.ico");
            this.imageList1.Images.SetKeyName(174, "Setup_6331.ico");
            this.imageList1.Images.SetKeyName(175, "SetupProjectWizard_5827.ico");
            this.imageList1.Images.SetKeyName(176, "setup-v.ico");
            this.imageList1.Images.SetKeyName(177, "Shortcut_8169.ico");
            this.imageList1.Images.SetKeyName(178, "ShowDiagramPane_280.ico");
            this.imageList1.Images.SetKeyName(179, "ShowPerformanceSession_7015.ico");
            this.imageList1.Images.SetKeyName(180, "ShowResultsPane_282.ico");
            this.imageList1.Images.SetKeyName(181, "ShowStartPage_6283.ico");
            this.imageList1.Images.SetKeyName(182, "SingleMessage_5727.ico");
            this.imageList1.Images.SetKeyName(183, "SingleOutput_8170.ico");
            this.imageList1.Images.SetKeyName(184, "SingleOutput-exclude_5830.ico");
            this.imageList1.Images.SetKeyName(185, "SoftwareDefinitionModel_11321.ico");
            this.imageList1.Images.SetKeyName(186, "Soundfile_461.ico");
            this.imageList1.Images.SetKeyName(187, "SQLServer_5728.ico");
            this.imageList1.Images.SetKeyName(188, "Strings_7959.ico");
            this.imageList1.Images.SetKeyName(189, "StyleSheet(css)_7483.ico");
            this.imageList1.Images.SetKeyName(190, "Table_748.ico");
            this.imageList1.Images.SetKeyName(191, "tapedrive.ico");
            this.imageList1.Images.SetKeyName(192, "TeamProjectCollection_12999.ico");
            this.imageList1.Images.SetKeyName(193, "TestsNotinaList_8548.ico");
            this.imageList1.Images.SetKeyName(194, "TFSServer_13310.ico");
            this.imageList1.Images.SetKeyName(195, "ToggleOfficeKeyboardScheme_7508.ico");
            this.imageList1.Images.SetKeyName(196, "ToolBarControl_710.ico");
            this.imageList1.Images.SetKeyName(197, "Type_527.ico");
            this.imageList1.Images.SetKeyName(198, "TypeDefinition_521.ico");
            this.imageList1.Images.SetKeyName(199, "UMLModelFile_13454.ico");
            this.imageList1.Images.SetKeyName(200, "uninterruptablepowersupply.ico");
            this.imageList1.Images.SetKeyName(201, "Union_534.ico");
            this.imageList1.Images.SetKeyName(202, "UniqueKey_8270.ico");
            this.imageList1.Images.SetKeyName(203, "usbcontroller.ico");
            this.imageList1.Images.SetKeyName(204, "UseCaseDiagramFile_usecasediagram_13447.ico");
            this.imageList1.Images.SetKeyName(205, "UserDefinedDataType_8271.ico");
            this.imageList1.Images.SetKeyName(206, "UserInterfaceEditor_5845.ico");
            this.imageList1.Images.SetKeyName(207, "videocontroller.ico");
            this.imageList1.Images.SetKeyName(208, "View_8933.ico");
            this.imageList1.Images.SetKeyName(209, "VirtualMachine.ico");
            this.imageList1.Images.SetKeyName(210, "VirtualMachines.ico");
            this.imageList1.Images.SetKeyName(211, "VSNETWebServiceDynamicDiscovery_8215.ico");
            this.imageList1.Images.SetKeyName(212, "Warning_grey_7315_16x16.ico");
            this.imageList1.Images.SetKeyName(213, "Warning_yellow_7231.ico");
            this.imageList1.Images.SetKeyName(214, "Warning_yellow_7231_16x16_cyan.ico");
            this.imageList1.Images.SetKeyName(215, "Warning_yellow_7231_31x32.ico");
            this.imageList1.Images.SetKeyName(216, "warning_yellow_7231_31x32_cyan.ico");
            this.imageList1.Images.SetKeyName(217, "WCFDataServices.ico");
            this.imageList1.Images.SetKeyName(218, "WebCustomControl(ASCX)_816.ico");
            this.imageList1.Images.SetKeyName(219, "WebForm(ASPX)_815.ico");
            this.imageList1.Images.SetKeyName(220, "WebForm(ASPX)_815_color.ico");
            this.imageList1.Images.SetKeyName(221, "WebFormTemplate_11274.ico");
            this.imageList1.Images.SetKeyName(222, "WebUserControl(ascx)_11270.ico");
            this.imageList1.Images.SetKeyName(223, "WindowsForm_817.ico");
            this.imageList1.Images.SetKeyName(224, "WindowsGroups_7309.ico");
            this.imageList1.Images.SetKeyName(225, "wmi_task.ico");
            this.imageList1.Images.SetKeyName(226, "XMLFile_828.ico");
            this.imageList1.Images.SetKeyName(227, "XMLSchema_798.ico");
            this.imageList1.Images.SetKeyName(228, "XSLTTransformfile_829.ico");
            // 
            // imageList2
            // 
            this.imageList2.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList2.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList2.ImageStream")));
            this.imageList2.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList2.Images.SetKeyName(0, "app.ico");
            this.imageList2.Images.SetKeyName(1, "blankcd.ico");
            this.imageList2.Images.SetKeyName(2, "cab.ico");
            this.imageList2.Images.SetKeyName(3, "camera.ico");
            this.imageList2.Images.SetKeyName(4, "cdmusic.ico");
            this.imageList2.Images.SetKeyName(5, "cellphone.ico");
            this.imageList2.Images.SetKeyName(6, "CONTACTS.ICO");
            this.imageList2.Images.SetKeyName(7, "document.ico");
            this.imageList2.Images.SetKeyName(8, "fax.ico");
            this.imageList2.Images.SetKeyName(9, "folderopen.ico");
            this.imageList2.Images.SetKeyName(10, "fonfile.ico");
            this.imageList2.Images.SetKeyName(11, "fonfont.ico");
            this.imageList2.Images.SetKeyName(12, "GenericMusicDoc.ico");
            this.imageList2.Images.SetKeyName(13, "GenericPicDoc.ico");
            this.imageList2.Images.SetKeyName(14, "GenMixedMediaDoc.ico");
            this.imageList2.Images.SetKeyName(15, "GenVideoDoc.ico");
            this.imageList2.Images.SetKeyName(16, "globe.ico");
            this.imageList2.Images.SetKeyName(17, "group.ico");
            this.imageList2.Images.SetKeyName(18, "help.ico");
            this.imageList2.Images.SetKeyName(19, "helpdoc.ico");
            this.imageList2.Images.SetKeyName(20, "homenet.ico");
            this.imageList2.Images.SetKeyName(21, "hotplug.ico");
            this.imageList2.Images.SetKeyName(22, "ICS client.ico");
            this.imageList2.Images.SetKeyName(23, "ICS host.ico");
            this.imageList2.Images.SetKeyName(24, "idr_dll.ico");
            this.imageList2.Images.SetKeyName(25, "internetconnection.ico");
            this.imageList2.Images.SetKeyName(26, "IPML.ICO");
            this.imageList2.Images.SetKeyName(27, "keys.ico");
            this.imageList2.Images.SetKeyName(28, "lan disconnect.ico");
            this.imageList2.Images.SetKeyName(29, "mail.ico");
            this.imageList2.Images.SetKeyName(30, "mp3device.ico");
            this.imageList2.Images.SetKeyName(31, "netfol.ico");
            this.imageList2.Images.SetKeyName(32, "newfolder.ico");
            this.imageList2.Images.SetKeyName(33, "Note.ico");
            this.imageList2.Images.SetKeyName(34, "otheroptions.ico");
            this.imageList2.Images.SetKeyName(35, "pda.ico");
            this.imageList2.Images.SetKeyName(36, "printer.ico");
            this.imageList2.Images.SetKeyName(37, "propertiesORoptions.ico");
            this.imageList2.Images.SetKeyName(38, "rc_bitmap.ico");
            this.imageList2.Images.SetKeyName(39, "scanner.ico");
            this.imageList2.Images.SetKeyName(40, "security.ico");
            this.imageList2.Images.SetKeyName(41, "sharedocuments.ico");
            this.imageList2.Images.SetKeyName(42, "sound.ico");
            this.imageList2.Images.SetKeyName(43, "textdoc.ico");
            this.imageList2.Images.SetKeyName(44, "user.ico");
            this.imageList2.Images.SetKeyName(45, "users.ico");
            this.imageList2.Images.SetKeyName(46, "video.ico");
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "큰 아이콘 보기",
            "작은 아이콘 보기",
            "목록 보기",
            "타일 보기",
            "자세히 보기"});
            this.comboBox1.Location = new System.Drawing.Point(318, 37);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 23);
            this.comboBox1.TabIndex = 6;
            this.comboBox1.Text = "보기";
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 255);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 15);
            this.label1.TabIndex = 7;
            this.label1.Text = "보기";
            // 
            // treeView1
            // 
            this.treeView1.ImageIndex = 0;
            this.treeView1.ImageList = this.imageList2;
            this.treeView1.Location = new System.Drawing.Point(494, 37);
            this.treeView1.Name = "treeView1";
            treeNode1.ImageIndex = 25;
            treeNode1.Name = "노드1";
            treeNode1.Text = "바탕화면";
            treeNode2.ImageIndex = 2;
            treeNode2.Name = "노드2";
            treeNode2.Text = "다운로드";
            treeNode3.ImageIndex = 2;
            treeNode3.Name = "노드3";
            treeNode3.Text = "C\\";
            treeNode4.ImageIndex = 2;
            treeNode4.Name = "노드4";
            treeNode4.Text = "D\\";
            treeNode5.ImageIndex = 22;
            treeNode5.Name = "노드0";
            treeNode5.SelectedImageIndex = 40;
            treeNode5.Text = "내 컴퓨터";
            this.treeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode5});
            this.treeView1.SelectedImageIndex = 0;
            this.treeView1.Size = new System.Drawing.Size(162, 262);
            this.treeView1.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(680, 80);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "노드 삽입";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(680, 109);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 10;
            this.button2.Text = "노드 삭제";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(671, 37);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(91, 23);
            this.textBox1.TabIndex = 11;
            // 
            // _11장
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1157, 581);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.radioButton5);
            this.Controls.Add(this.radioButton4);
            this.Controls.Add(this.radioButton3);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.listView1);
            this.Name = "_11장";
            this.Text = "_11장";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ImageList imageList3;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private ImageList imageList1;
        private ImageList imageList2;
        private ComboBox comboBox1;
        private Label label1;
        private TreeView treeView1;
        private Button button1;
        private Button button2;
        private TextBox textBox1;
    }
}