using Newtonsoft.Json;

namespace NoteTaker;

public partial class Form1 : Form
{
    private readonly string notesFilePath;
    private NoteData noteData;

    public Form1()
    {
        InitializeComponent();
        
        // Store notes in user's Documents folder as JSON
        string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        notesFilePath = Path.Combine(documentsPath, "NoteTakerData.json");
        
        noteData = new NoteData();
        
        // Load existing notes on startup
        LoadNotes();
    }

    private void LoadNotes()
    {
        if (File.Exists(notesFilePath))
        {
            try
            {
                string json = File.ReadAllText(notesFilePath);
                noteData = JsonConvert.DeserializeObject<NoteData>(json) ?? new NoteData();
                txtNotes.Text = noteData.Content;
                UpdateStatus($"Loaded notes (Last saved: {noteData.LastModified:g})");
            }
            catch (JsonException)
            {
                UpdateStatus("Error reading notes file - starting fresh");
                noteData = new NoteData();
            }
        }
        else
        {
            UpdateStatus("Ready - No saved notes found");
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            noteData.Content = txtNotes.Text;
            noteData.LastModified = DateTime.Now;
            noteData.SaveCount++;
            
            // Serialize to JSON using Newtonsoft.Json
            string json = JsonConvert.SerializeObject(noteData, Formatting.Indented);
            File.WriteAllText(notesFilePath, json);
            
            UpdateStatus($"Notes saved (Save #{noteData.SaveCount}) at {DateTime.Now:HH:mm:ss}");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving notes: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Are you sure you want to clear all notes?", "Confirm Clear",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            txtNotes.Clear();
            noteData.Content = "";
            UpdateStatus("Notes cleared");
        }
    }

    private void btnAbout_Click(object sender, EventArgs e)
    {
        // Show app info including dependency info
        var aboutInfo = new
        {
            App = "NoteTaker",
            Version = "1.0.0",
            Author = "Nguyen Duc Tam",
            Course = "SWE40006 - Software Deployment and Evolution",
            Dependencies = new[] { "Newtonsoft.Json v13.0.3" }
        };
        
        string jsonInfo = JsonConvert.SerializeObject(aboutInfo, Formatting.Indented);
        
        MessageBox.Show(
            $"NoteTaker Application\nVersion 1.0.0\n\n" +
            $"A note-taking app with JSON storage\n" +
            $"Created for SWE40006\n\n" +
            $"Author: Nguyen Duc Tam\n\n" +
            $"Dependencies:\n- Newtonsoft.Json",
            "About",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void UpdateStatus(string message)
    {
        lblStatus.Text = message;
    }

    private void txtNotes_TextChanged(object sender, EventArgs e)
    {
        int wordCount = txtNotes.Text.Split(new[] { ' ', '\n', '\r' }, 
            StringSplitOptions.RemoveEmptyEntries).Length;
        int charCount = txtNotes.Text.Length;
        lblWordCount.Text = $"Words: {wordCount} | Characters: {charCount}";
    }
}

// Data class for JSON serialization
public class NoteData
{
    public string Content { get; set; } = "";
    public DateTime LastModified { get; set; } = DateTime.Now;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public int SaveCount { get; set; } = 0;
}
