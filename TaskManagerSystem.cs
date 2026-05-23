using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TaskManagementSystem;

namespace TaskManagementSystem
{
    public partial class Form1 : Form
    {
        // Queue for main tasks
        Queue<ProjectTask> tasks = new Queue<ProjectTask>();

        // List for searching and storing all tasks
        List<ProjectTask> allTasks = new List<ProjectTask>();

        int id = 1;

        public Form1()
        {
            InitializeComponent();
        }

        // Display tasks in ComboBox (for selecting parent)
        public void LoadTasksToCombo()
        {
            cmbParentTask.Items.Clear();

            foreach (var t in allTasks)
            {
                AddToCombo(t, "");
            }
        }

        // Recursive display for ComboBox
        public void AddToCombo(AbstractTask task, string space)
        {
            cmbParentTask.Items.Add(space + task.Id + " - " + task.Title);

            foreach (var sub in task.SubTasks)
            {
                AddToCombo(sub, space + "   ");
            }
        }

        // Add main task
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int priority;

            if (!int.TryParse(txtPriority.Text, out priority) || priority < 1 || priority > 5)
            {
                MessageBox.Show("Invalid priority (1-5)");
                return;
            }

            ProjectTask t = new ProjectTask();
            t.Id = id++;
            t.Title = txtTask.Text;
            t.Priority = priority;

            tasks.Enqueue(t);
            allTasks.Add(t);

            txtTask.Clear();
            txtPriority.Clear();

            LoadTasksToCombo();

            MessageBox.Show("Task Added");
        }

        // Add subtask
        private void btnAddSubtask_Click(object sender, EventArgs e)
        {
            if (cmbParentTask.SelectedIndex == -1)
            {
                MessageBox.Show("Select parent task");
                return;
            }

            int priority;

            if (!int.TryParse(txtSubPriority.Text, out priority) || priority < 1 || priority > 5)
            {
                MessageBox.Show("Invalid priority (1-5)");
                return;
            }

            string selected = cmbParentTask.SelectedItem.ToString();
            int parentId = int.Parse(selected.Split('-')[0].Trim());

            ProjectTask parent = FindTask(parentId);

            if (parent == null)
            {
                MessageBox.Show("Parent not found");
                return;
            }

            ProjectTask sub = new ProjectTask();
            sub.Id = id++;
            sub.Title = txtSubTaskTitle.Text;
            sub.Priority = priority;

            parent.SubTasks.Add(sub);

            txtSubTaskTitle.Clear();
            txtSubPriority.Clear();

            LoadTasksToCombo();

            MessageBox.Show("Subtask Added");
        }

        // Show all tasks in ListBox
        private void btnShow_Click(object sender, EventArgs e)
        {
            lstTasks.Items.Clear();

            foreach (var t in tasks)
            {
                DisplayTask(t, "");
            }
        }

        // Recursive display for ListBox
        public void DisplayTask(AbstractTask task, string space)
        {
            lstTasks.Items.Add(space + task.GetDetails());

            foreach (var sub in task.SubTasks)
            {
                DisplayTask(sub, space + "   ");
            }
        }

        // Find task by ID
        public ProjectTask FindTask(int id)
        {
            foreach (var t in allTasks)
            {
                ProjectTask found = FindRecursive(t, id);
                if (found != null)
                    return found;
            }

            return null;
        }

        // Recursive search
        public ProjectTask FindRecursive(AbstractTask task, int id)
        {
            if (task.Id == id)
                return (ProjectTask)task;

            foreach (var sub in task.SubTasks)
            {
                ProjectTask found = FindRecursive(sub, id);
                if (found != null)
                    return found;
            }

            return null;
        }

        // Delete task
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int deleteId;

            if (!int.TryParse(txtDeleteId.Text, out deleteId))
            {
                MessageBox.Show("Enter valid ID");
                return;
            }

            DeleteTask(deleteId);

            LoadTasksToCombo();
            lstTasks.Items.Clear();

            MessageBox.Show("Task Deleted Successfully");
        }

        // Delete main or subtask
        public void DeleteTask(int id)
        {
            for (int i = 0; i < allTasks.Count; i++)
            {
                if (allTasks[i].Id == id)
                {
                    allTasks.RemoveAt(i);
                    return;
                }

                if (DeleteRecursive(allTasks[i], id))
                    return;
            }

            MessageBox.Show("Task not found");
        }

        // Recursive delete
        public bool DeleteRecursive(AbstractTask task, int id)
        {
            for (int i = 0; i < task.SubTasks.Count; i++)
            {
                if (task.SubTasks[i].Id == id)
                {
                    task.SubTasks.RemoveAt(i);
                    return true;
                }

                if (DeleteRecursive(task.SubTasks[i], id))
                    return true;
            }

            return false;
        }

        // Count all subtasks
        private void btnCount_Click(object sender, EventArgs e)
        {
            int total = 0;

            foreach (var t in allTasks)
            {
                total += CountSubTasks(t);
            }

            MessageBox.Show("Total Subtasks: " + total);
        }

        // Recursive counting
        public int CountSubTasks(AbstractTask task)
        {
            int count = task.SubTasks.Count;

            foreach (var sub in task.SubTasks)
            {
                count += CountSubTasks(sub);
            }

            return count;
        }

        // Search task  
        private void btnSearch_Click(object sender, EventArgs e)
        {
            int searchId;

            if (!int.TryParse(txtSearchId.Text, out searchId))
            {
                MessageBox.Show("Enter valid ID");
                return;
            }

            ProjectTask result = FindTask(searchId);

            if (result == null)
            {
                MessageBox.Show("Task not found");
                return;
            }

            MessageBox.Show("Found:\n" + result.GetDetails());
        }
    }
}