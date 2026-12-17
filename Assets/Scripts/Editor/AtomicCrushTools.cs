using System.IO;
using System.Linq;
using AtomicCrush;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Menu « Atomic Crush » : ordre des niveaux, vérification des équations et export Android.</summary>
public static class AtomicCrushTools
{
    const string ReportPath = "Logs/atomic-crush.txt";

    [MenuItem("Atomic Crush/Vérifier les équations et l'ordre des niveaux", priority = 0)]
    static void Check()
    {
        var first = new[] { "Assets/Scenes/Preload.unity", "Assets/Scenes/MainMenu/MainMenu.unity" };
        var levels = Reactions.SceneOrder.Select(name => $"Assets/Scenes/Levels/{name}.unity");
        EditorBuildSettings.scenes = first.Concat(levels).Select(path => new EditorBuildSettingsScene(path, true)).ToArray();

        string report = "";
        foreach (var name in Reactions.SceneOrder)
        {
            var reaction = Reactions.ForScene(name);
            var answers = reaction.Terms.Select(term => term.Answer).ToArray();
            var start = reaction.Terms.Select(term => term.Start).ToArray();
            bool ok = reaction.IsBalanced(answers) && !reaction.IsBalanced(start) && reaction.Missing != null;
            report += $"{(ok ? "OK   " : "ERREUR")} {name} : {reaction.Equation(answers, false)}\n";
        }
        File.WriteAllText(ReportPath, report);
        AssetDatabase.SaveAssets();
        Debug.Log(report);
    }

    /// <summary>Pendant le jeu : passe l'équilibrage, puis attrape un atome utile à chaque clic.</summary>
    [MenuItem("Atomic Crush/Essai : étape suivante", priority = 1)]
    static void TestStep()
    {
        var flow = Object.FindFirstObjectByType<LevelFlow>();
        if (flow != null) flow.TestStep();
    }

    [MenuItem("Atomic Crush/Exporter l'APK Android", priority = 20)]
    static void Export()
    {
        Check();
        File.WriteAllText(ReportPath, "En cours");
        PlayerSettings.productName = "Atomic Crush";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.atomiccrush.jeu");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.bundleVersionCode++;
        EditorUserBuildSettings.buildAppBundle = false;
        AssetDatabase.SaveAssets();
        EditorApplication.delayCall += Build;
    }

    static void Build()
    {
        Directory.CreateDirectory("Builds");
        var report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, "Builds/AtomicCrush.apk", BuildTarget.Android, BuildOptions.None);
        string text = $"{report.summary.result} en {report.summary.totalTime:mm\\:ss}, {report.summary.totalErrors} erreur(s)\n";
        foreach (var step in report.steps)
            foreach (var message in step.messages)
                if (message.type == LogType.Error || message.type == LogType.Exception) text += $"[{step.name}] {message.content}\n";
        File.WriteAllText(ReportPath, text);
    }
}
