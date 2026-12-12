MessageBox.Show("Открыт 3проект: " + RengaApp.Project.ProjectInfo.Name);

using Renga;
string filePath = RengaApp.Project.FilePath;
if (string.IsNullOrEmpty(filePath))
{
    Print("Проект еще ни разу не был сохранен на диск!");
}
else
{
    Print("Путь к открытому проекту: " + filePath);
}