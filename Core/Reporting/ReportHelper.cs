using Core.WebDriver;
using Core.API;

namespace Core.Reporting;

public static class ReportHelper
{
    public static async Task<string> CaptureScreenshotOnFailure(PlaywrightDriverManager driverManager, string scenarioName)
    {
        try
        {
            var screenshotName = $"FAILED_{scenarioName.Replace(" ", "_")}";
            var screenshotPath = await driverManager.CaptureScreenshotAsync(screenshotName);

            if (!string.IsNullOrEmpty(screenshotPath))
            {
                ExtentReportManager.Instance.AttachScreenshot(screenshotPath, "Failure Screenshot");
            }

            return screenshotPath;
        }
        catch (Exception ex)
        {
            ExtentReportManager.Instance.LogWarning($"Failed to capture screenshot: {ex.Message}");
            return string.Empty;
        }
    }

    public static async Task AttachApiDetailsOnFailureAsync(ApiClient apiClient)
    {
        try
        {
            var requestDetails = await apiClient.GetRequestDetailsAsync();
            var responseDetails = await apiClient.GetResponseDetailsAsync();

            ExtentReportManager.Instance.AttachApiDetails(requestDetails, responseDetails);
        }
        catch (Exception ex)
        {
            ExtentReportManager.Instance.LogWarning($"Failed to attach API details: {ex.Message}");
        }
    }

    public static async Task<string> CaptureTraceOnFailure(PlaywrightDriverManager driverManager)
    {
        try
        {
            var tracePath = await driverManager.StopTracingAsync();

            if (!string.IsNullOrEmpty(tracePath))
            {
                ExtentReportManager.Instance.AttachTrace(tracePath);
            }

            return tracePath;
        }
        catch (Exception ex)
        {
            ExtentReportManager.Instance.LogWarning($"Failed to capture trace: {ex.Message}");
            return string.Empty;
        }
    }

    public static void LogStepWithScreenshot(string stepDescription, string screenshotPath)
    {
        ExtentReportManager.Instance.LogInfo(stepDescription);

        if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
        {
            ExtentReportManager.Instance.AttachScreenshot(screenshotPath);
        }
    }

    public static void LogTestData(Dictionary<string, object> testData)
    {
        var dataTable = "<table style='border: 1px solid #ddd; border-collapse: collapse; width: 100%;'>" +
                       "<tr style='background-color: #4CAF50; color: white;'>" +
                       "<th style='padding: 12px; text-align: left;'>Key</th>" +
                       "<th style='padding: 12px; text-align: left;'>Value</th>" +
                       "</tr>";

        foreach (var item in testData)
        {
            dataTable += $"<tr style='border: 1px solid #ddd;'>" +
                        $"<td style='padding: 8px;'>{item.Key}</td>" +
                        $"<td style='padding: 8px;'>{item.Value}</td>" +
                        $"</tr>";
        }

        dataTable += "</table>";

        ExtentReportManager.Instance.LogInfo(dataTable);
    }
}