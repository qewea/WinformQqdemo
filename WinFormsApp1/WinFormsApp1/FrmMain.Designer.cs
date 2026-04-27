﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿namespace qqDest
{
    partial class FrmMain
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
            groupBox1 = new GroupBox();
            lstFriends = new ListBox();
            groupBox2 = new GroupBox();
            rtxtChat = new RichTextBox();
            btnSend = new Button();
            txtMessage = new TextBox();
            menuStrip1 = new MenuStrip();
            个人信息ToolStripMenuItem = new ToolStripMenuItem();
            修改ToolStripMenuItem = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lstFriends);
            groupBox1.Location = new Point(28, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 543);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "好友框";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // lstFriends
            // 
            lstFriends.Dock = DockStyle.Fill;
            lstFriends.FormattingEnabled = true;
            lstFriends.Location = new Point(3, 23);
            lstFriends.Name = "lstFriends";
            lstFriends.Size = new Size(244, 517);
            lstFriends.TabIndex = 0;
            lstFriends.SelectedIndexChanged += lstFriends_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rtxtChat);
            groupBox2.Controls.Add(btnSend);
            groupBox2.Controls.Add(txtMessage);
            groupBox2.Location = new Point(284, 36);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(631, 543);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "聊天框";
            // 
            // rtxtChat
            // 
            rtxtChat.Location = new Point(6, 26);
            rtxtChat.Name = "rtxtChat";
            rtxtChat.Size = new Size(619, 440);
            rtxtChat.TabIndex = 0;
            rtxtChat.Text = "";
            // 
            // btnSend
            // 
            btnSend.Location = new Point(545, 472);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(80, 27);
            btnSend.TabIndex = 2;
            btnSend.Text = "发送";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(6, 472);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(533, 27);
            txtMessage.TabIndex = 1;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 个人信息ToolStripMenuItem, 修改ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(948, 28);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // 个人信息ToolStripMenuItem
            // 

            个人信息ToolStripMenuItem.Name = "个人信息ToolStripMenuItem";
            个人信息ToolStripMenuItem.Size = new Size(83, 24);
            个人信息ToolStripMenuItem.Text = "个人信息";
            个人信息ToolStripMenuItem.Click += 个人信息ToolStripMenuItem_Click;
            // 
            // 修改ToolStripMenuItem
            // 

            修改ToolStripMenuItem.Name = "修改ToolStripMenuItem";
            修改ToolStripMenuItem.Size = new Size(83, 24);
            修改ToolStripMenuItem.Text = "账号修改";
            修改ToolStripMenuItem.Click += 修改ToolStripMenuItem_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(948, 608);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMain";
            Text = "QQ";
            FormClosing += FrmMain_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem 个人信息ToolStripMenuItem;
        private ToolStripMenuItem 修改ToolStripMenuItem;
        private ListBox lstFriends;
        private RichTextBox rtxtChat;
        private TextBox txtMessage;
        private Button btnSend;
    }
}