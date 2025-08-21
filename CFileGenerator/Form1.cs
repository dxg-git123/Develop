
using System.Text;

namespace CFileGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string GenerateHeaderFile()
        {
            StringBuilder sb = new StringBuilder();

            // 文件头注释
            sb.AppendLine($"/*");
            sb.AppendLine($"*********************************************************************");
            sb.AppendLine($"*   文件名: {textBox1.Text}.h");
            sb.AppendLine($"*   描述: {textBox1.Text}模块头文件");
            sb.AppendLine($"*   作者: {textBox2.Text}");
            sb.AppendLine($"*   创建日期: {DateTime.Now:yyyy-MM-dd}");
            sb.AppendLine($"*   版权声明: Copyright (C){DateTime.Now:yyyy},ART Technology");
            sb.AppendLine($"*   版本历史: v1.0.0 - {DateTime.Now:yyyy-MM-dd} - 初始版本");
            sb.AppendLine($"*             ");
            sb.AppendLine($"*********************************************************************");
            sb.AppendLine($"*/\n");
            // 保护宏
            string guardMacro = $"__{textBox1.Text.ToUpper()}_H";
            sb.AppendLine($"#ifndef {guardMacro}");
            sb.AppendLine($"#define {guardMacro}\n");

            // 包含头文件
            sb.AppendLine($"/****************************包含头文件*****************************/\n");
            // 包含标准库
            if (checkBox1.Checked)
            {
                sb.AppendLine("#include <stdint.h>");
                sb.AppendLine("#include <stdio.h>");
                sb.AppendLine("#include <string.h>");
                sb.AppendLine("#include <stdbool.h>\n");
            }



            // 宏定义
            sb.AppendLine($"/****************************宏定义*********************************/\n");

            // 类型定义
            sb.AppendLine($"/****************************类型定义*******************************/\n");



            // 变量声明
            sb.AppendLine($"/****************************变量声明*******************************/\n");


            // 函数声明
            sb.AppendLine($"/****************************函数声明*******************************/\n");



            // 结束保护宏
            sb.AppendLine($"#endif // {guardMacro}\n");

            return sb.ToString();
        }

        private string GenerateSourceFile()
        {
            StringBuilder sb = new StringBuilder();

            // 文件头注释
            sb.AppendLine($"/*");
            sb.AppendLine($"*********************************************************************");
            sb.AppendLine($"*   文件名: {textBox1.Text}.c");
            sb.AppendLine($"*   描述: {textBox1.Text}模块实现");
            sb.AppendLine($"*   作者: {textBox2.Text}");
            sb.AppendLine($"*   创建日期: {DateTime.Now:yyyy-MM-dd}");
            sb.AppendLine($"*   版权声明: Copyright (C){DateTime.Now:yyyy},ART Technology");
            sb.AppendLine($"*   版本历史: v1.0.0 - {DateTime.Now:yyyy-MM-dd} - 初始版本");
            sb.AppendLine($"*             ");
            sb.AppendLine($"*********************************************************************");
            sb.AppendLine($"*/\n");
            // 包含头文件
            sb.AppendLine($"/*****************包含头文件****************************************/\n");
            sb.AppendLine($"#include \"{textBox1.Text}.h\"\n");

            // 私有宏定义
            sb.AppendLine($"/****************************私有宏定义*****************************/\n");
            // 私有类型定义
            sb.AppendLine($"/****************************私有类型定义***************************/\n");

            // 静态变量
            sb.AppendLine($"/****************************静态变量*******************************/\n");

            // 全局变量
            sb.AppendLine($"/****************************全局变量*******************************/\n");

            // 函数实现
            sb.AppendLine($"/****************************函数实现*******************************/\n");

            sb.AppendLine($"/*");
            sb.AppendLine($"*********************************************************************");
            sb.AppendLine($"*  函数名：");
            sb.AppendLine($"*  功能描述：");
            sb.AppendLine($"*  形参：");
            sb.AppendLine($"*  返回值：");
            sb.AppendLine($"*********************************************************************");
            sb.AppendLine($"*/");
            sb.AppendLine($"");
            sb.AppendLine($"");
            sb.AppendLine($"");
            sb.AppendLine($"");
            sb.AppendLine($"");
            sb.AppendLine($"");
            sb.AppendLine($"");
            sb.AppendLine($"");
            sb.AppendLine($"");
            sb.AppendLine($"");
            sb.AppendLine($"/*{textBox1.Text}.c End */");
            sb.AppendLine($"");
            return sb.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("请输入文件名", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "选择文件保存位置";

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string path = folderDialog.SelectedPath;
                    string fileName = textBox1.Text;

                    try
                    {
                        string headerFile = Path.Combine(path, $"{fileName}.h");
                        string sourceFile = Path.Combine(path, $"{fileName}.c");

                        // 生成头文件内容
                        string headerContent = GenerateHeaderFile();
                        File.WriteAllText(headerFile, headerContent);

                        // 生成源文件内容
                        string sourceContent = GenerateSourceFile();
                        File.WriteAllText(sourceFile, sourceContent);

                        MessageBox.Show($"文件已成功生成到:\n{headerFile}\n{sourceFile}",
                                        "成功",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);

                        // 可选：打开资源管理器查看文件
                        if (MessageBox.Show("是否打开文件所在位置?", "打开位置",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{headerFile}\"");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"生成文件时出错:\n{ex.Message}",
                                        "错误",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void 使用说明ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("在文件名输入框中写入文件名称，不用写扩展名\n在作者输入框中输入作者名称\n可选是否在生成的h文件中是否包含C标准库头文件\n配置好后点击生成，按照提示点击");
        }

        private void 版本历史ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("V1.0 初版");
        }
    }
}

