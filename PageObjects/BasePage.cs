using Microsoft.Playwright;
using Core.WebDriver;
using Core.Configuration;
using Core.Utilities;

namespace PageObjects;

public abstract class BasePage
{
    protected readonly DriverContext DriverContext;
    protected IPage Page => DriverContext.Page;
    protected readonly TestSettings Settings;
    protected readonly int DefaultTimeout;

    protected BasePage(DriverContext driverContext)
    {
        Settings = ConfigurationManager.Instance.GetSettings();
        DefaultTimeout = Settings.BrowserSettings.Timeout;
        DriverContext = driverContext;
    }

    #region Navigation

    public async Task NavigateToAsync(string url)
    {
        Logger.Info($"Navigating to: {url}");
        await Page.GotoAsync(url, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle,
            Timeout = DefaultTimeout
        });
    }

    public async Task NavigateToBaseUrlAsync()
    {
        await NavigateToAsync(Settings.Environment.BaseUrl);
    }

    public async Task ReloadPageAsync()
    {
        Logger.Info("Reloading page");
        await Page.ReloadAsync(new PageReloadOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle
        });
    }

    public async Task GoBackAsync()
    {
        Logger.Info("Navigating back");
        await Page.GoBackAsync();
    }

    public string GetCurrentUrl()
    {
        return Page.Url;
    }

    public async Task<string> GetPageTitleAsync()
    {
        return await Page.TitleAsync();
    }

    #endregion

    #region Element Interactions

    protected async Task ClickAsync(ILocator locator, bool force = false)
    {
        Logger.Debug($"Clicking element");
        await locator.ClickAsync(new LocatorClickOptions
        {
            Force = force,
            Timeout = DefaultTimeout
        });
    }

    protected async Task DoubleClickAsync(ILocator locator)
    {
        Logger.Debug($"Double clicking element");
        await locator.DblClickAsync(new LocatorDblClickOptions
        {
            Timeout = DefaultTimeout
        });
    }

    protected async Task RightClickAsync(ILocator locator)
    {
        Logger.Debug($"Right clicking element");
        await locator.ClickAsync(new LocatorClickOptions
        {
            Button = MouseButton.Right,
            Timeout = DefaultTimeout
        });
    }

    protected async Task TypeAsync(ILocator locator, string text, bool clear = true)
    {
        Logger.Debug($"Typing into element");

        if (clear)
        {
            await locator.ClearAsync();
        }

        await locator.FillAsync(text, new LocatorFillOptions
        {
            Timeout = DefaultTimeout
        });
    }

    protected async Task TypeSlowlyAsync(ILocator locator, string text, int delayMs = 100)
    {
        Logger.Debug($"Typing slowly into element");
        await locator.ClearAsync();
        await locator.PressSequentiallyAsync(text, new LocatorPressSequentiallyOptions
        {
            Delay = delayMs,
            Timeout = DefaultTimeout
        });
    }

    protected async Task PressKeyAsync(ILocator locator, string key)
    {
        Logger.Debug($"Pressing key '{key}' on element");
        await locator.PressAsync(key);
    }

    protected async Task SelectByValueAsync(ILocator locator, string value)
    {
        Logger.Debug($"Selecting option by value '{value}'");
        await locator.SelectOptionAsync(new SelectOptionValue { Value = value });
    }

    protected async Task SelectByLabelAsync(ILocator locator, string label)
    {
        Logger.Debug($"Selecting option by label '{label}'");
        await locator.SelectOptionAsync(new SelectOptionValue { Label = label });
    }

    protected async Task SelectByIndexAsync(ILocator locator, int index)
    {
        Logger.Debug($"Selecting option by index '{index}'");
        await locator.SelectOptionAsync(new SelectOptionValue { Index = index });
    }

    protected async Task CheckAsync(ILocator locator)
    {
        Logger.Debug($"Checking element");
        await locator.CheckAsync(new LocatorCheckOptions
        {
            Timeout = DefaultTimeout
        });
    }

    protected async Task UncheckAsync(ILocator locator)
    {
        Logger.Debug($"Unchecking element");
        await locator.UncheckAsync(new LocatorUncheckOptions
        {
            Timeout = DefaultTimeout
        });
    }

    protected async Task HoverAsync(ILocator locator)
    {
        Logger.Debug($"Hovering over element");
        await locator.HoverAsync(new LocatorHoverOptions
        {
            Timeout = DefaultTimeout
        });
    }

    protected async Task FocusAsync(ILocator locator)
    {
        Logger.Debug($"Focusing on element");
        await locator.FocusAsync();
    }

    protected async Task BlurAsync(ILocator locator)
    {
        Logger.Debug($"Blurring element");
        await locator.BlurAsync();
    }

    #endregion

    #region Element State & Properties

    protected async Task<bool> IsVisibleAsync(ILocator locator, int? timeout = null)
    {
        try
        {
            return await locator.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }

    protected async Task<bool> IsHiddenAsync(ILocator locator)
    {
        return await locator.IsHiddenAsync();
    }

    protected async Task<bool> IsEnabledAsync(ILocator locator)
    {
        return await locator.IsEnabledAsync(new LocatorIsEnabledOptions
        {
            Timeout = DefaultTimeout
        });
    }

    protected async Task<bool> IsDisabledAsync(ILocator locator)
    {
        return await locator.IsDisabledAsync();
    }

    protected async Task<bool> IsCheckedAsync(ILocator locator)
    {
        return await locator.IsCheckedAsync();
    }

    protected async Task<bool> IsEditableAsync(ILocator locator)
    {
        return await locator.IsEditableAsync();
    }

    protected async Task<string> GetTextAsync(ILocator locator)
    {
        Logger.Debug($"Getting text from element");
        return await locator.TextContentAsync() ?? string.Empty;
    }

    protected async Task<string> GetInnerTextAsync(ILocator locator)
    {
        return await locator.InnerTextAsync() ?? string.Empty;
    }

    protected async Task<string> GetInnerHtmlAsync(ILocator locator)
    {
        return await locator.InnerHTMLAsync() ?? string.Empty;
    }

    protected async Task<string> GetAttributeAsync(ILocator locator, string attributeName)
    {
        Logger.Debug($"Getting attribute '{attributeName}' from element");
        return await locator.GetAttributeAsync(attributeName) ?? string.Empty;
    }

    protected async Task<string> GetValueAsync(ILocator locator)
    {
        return await locator.InputValueAsync() ?? string.Empty;
    }

    protected async Task<int> GetElementCountAsync(ILocator locator)
    {
        return await locator.CountAsync();
    }

    protected async Task<LocatorBoundingBoxResult?> GetBoundingBoxAsync(ILocator locator)
    {
        return await locator.BoundingBoxAsync();
    }

    #endregion

    #region Waits

    protected async Task WaitForVisibleAsync(ILocator locator, int? timeout = null)
    {
        Logger.Debug($"Waiting for element to be visible");
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = timeout ?? DefaultTimeout
        });
    }

    protected async Task WaitForHiddenAsync(ILocator locator, int? timeout = null)
    {
        Logger.Debug($"Waiting for element to be hidden");
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = timeout ?? DefaultTimeout
        });
    }

    protected async Task WaitForAttachedAsync(ILocator locator, int? timeout = null)
    {
        Logger.Debug($"Waiting for element to be attached");
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Attached,
            Timeout = timeout ?? DefaultTimeout
        });
    }

    protected async Task WaitForDetachedAsync(ILocator locator, int? timeout = null)
    {
        Logger.Debug($"Waiting for element to be detached");
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Detached,
            Timeout = timeout ?? DefaultTimeout
        });
    }

    protected async Task WaitForUrlContainsAsync(string urlPart, int? timeout = null)
    {
        Logger.Debug($"Waiting for URL to contain: {urlPart}");
        await Page.WaitForURLAsync($"**/*{urlPart}*", new PageWaitForURLOptions
        {
            Timeout = timeout ?? DefaultTimeout
        });
    }

    protected async Task WaitForUrlAsync(string urlPattern, int? timeout = null)
    {
        Logger.Debug($"Waiting for URL to match: {urlPattern}");
        await Page.WaitForURLAsync(urlPattern, new PageWaitForURLOptions
        {
            Timeout = timeout ?? DefaultTimeout
        });
    }

    protected async Task WaitForLoadStateAsync(LoadState loadState = LoadState.NetworkIdle)
    {
        Logger.Debug($"Waiting for load state: {loadState}");
        await Page.WaitForLoadStateAsync(loadState);
    }

    protected async Task WaitForPageLoadAsync()
    {
        await WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    protected async Task WaitForPageLoadAsync(ILocator element, int? timeout = null)
    {
        Logger.Debug($"Waiting for page load and element to be visible");
        await WaitForLoadStateAsync(LoadState.NetworkIdle);
        await WaitForVisibleAsync(element, timeout);
    }

    protected async Task WaitAsync(int milliseconds)
    {
        Logger.Debug($"Waiting for {milliseconds}ms");
        await Task.Delay(milliseconds);
    }

    #endregion

    #region JavaScript Execution

    protected async Task<T> ExecuteJavaScriptAsync<T>(string script)
    {
        Logger.Debug($"Executing JavaScript: {script}");
        return await Page.EvaluateAsync<T>(script);
    }

    protected async Task<T> ExecuteJavaScriptOnElementAsync<T>(ILocator locator, string script)
    {
        Logger.Debug($"Executing JavaScript on element: {script}");
        return await locator.EvaluateAsync<T>(script);
    }

    protected async Task ScrollIntoViewAsync(ILocator locator)
    {
        Logger.Debug($"Scrolling element into view");
        await locator.ScrollIntoViewIfNeededAsync();
    }

    protected async Task ScrollToTopAsync()
    {
        await Page.EvaluateAsync("window.scrollTo(0, 0)");
    }

    protected async Task ScrollToBottomAsync()
    {
        await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
    }

    protected async Task ScrollByAsync(int x, int y)
    {
        await Page.EvaluateAsync($"window.scrollBy({x}, {y})");
    }

    #endregion

    #region iFrame Handling

    protected IFrame GetFrameByName(string name)
    {
        Logger.Debug($"Getting frame by name: {name}");
        return Page.Frame(name) ?? throw new InvalidOperationException($"Frame with name '{name}' not found");
    }

    protected IFrame GetFrameByUrl(string url)
    {
        Logger.Debug($"Getting frame by URL: {url}");
        return Page.Frames.FirstOrDefault(f => f.Url.Contains(url))
            ?? throw new InvalidOperationException($"Frame with URL containing '{url}' not found");
    }

    protected IFrameLocator GetFrameLocator(string selector)
    {
        Logger.Debug($"Getting frame locator: {selector}");
        return Page.FrameLocator(selector);
    }

    protected IFrameLocator GetFrameLocator(ILocator locator)
    {
        Logger.Debug($"Getting frame locator from ILocator");
        return locator.ContentFrame;
    }

    protected async Task<IFrame> WaitForFrameAsync(string nameOrUrl, int? timeout = null)
    {
        Logger.Debug($"Waiting for frame: {nameOrUrl}");

        var startTime = DateTime.Now;
        var timeoutMs = timeout ?? DefaultTimeout;

        while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
        {
            var frame = Page.Frames.FirstOrDefault(f =>
                f.Name == nameOrUrl || f.Url.Contains(nameOrUrl));

            if (frame != null)
            {
                return frame;
            }

            await Task.Delay(100);
        }

        throw new TimeoutException($"Frame '{nameOrUrl}' not found within {timeoutMs}ms");
    }

    protected async Task<T> WithFrameAsync<T>(string frameSelector, Func<IFrameLocator, Task<T>> action)
    {
        Logger.Debug($"Executing action in frame: {frameSelector}");
        var frameLocator = Page.FrameLocator(frameSelector);
        return await action(frameLocator);
    }

    protected async Task WithFrameAsync(string frameSelector, Func<IFrameLocator, Task> action)
    {
        Logger.Debug($"Executing action in frame: {frameSelector}");
        var frameLocator = Page.FrameLocator(frameSelector);
        await action(frameLocator);
    }

    protected IReadOnlyList<IFrame> GetAllFrames()
    {
        return Page.Frames;
    }

    protected IFrame GetMainFrame()
    {
        return Page.MainFrame;
    }

    #endregion

    #region Alerts & Dialogs

    protected void AcceptDialog()
    {
        Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();
    }

    protected void DismissDialog()
    {
        Page.Dialog += async (_, dialog) => await dialog.DismissAsync();
    }

    protected void HandleDialog(Func<IDialog, Task> handler)
    {
        Page.Dialog += async (_, dialog) => await handler(dialog);
    }

    #endregion

    #region File Upload & Download

    protected async Task UploadFileAsync(ILocator locator, string filePath)
    {
        Logger.Info($"Uploading file: {filePath}");
        await locator.SetInputFilesAsync(filePath);
    }

    protected async Task UploadFilesAsync(ILocator locator, string[] filePaths)
    {
        Logger.Info($"Uploading {filePaths.Length} files");
        await locator.SetInputFilesAsync(filePaths);
    }

    protected async Task ClearUploadedFilesAsync(ILocator locator)
    {
        Logger.Info("Clearing uploaded files");
        await locator.SetInputFilesAsync(new string[] { });
    }

    protected async Task<IDownload> WaitForDownloadAsync(Func<Task> triggerDownloadAction)
    {
        Logger.Info("Waiting for download");
        var downloadTask = Page.WaitForDownloadAsync();
        await triggerDownloadAction();
        return await downloadTask;
    }

    protected async Task<string> DownloadFileAsync(Func<Task> triggerDownloadAction, string savePath)
    {
        Logger.Info($"Downloading file to: {savePath}");
        var download = await WaitForDownloadAsync(triggerDownloadAction);
        await download.SaveAsAsync(savePath);
        Logger.Info($"File downloaded: {savePath}");
        return savePath;
    }

    #endregion

    #region Screenshots

    public async Task<string> TakeScreenshotAsync(string fileName)
    {
        var screenshotPath = Path.Combine(
            Settings.Reporting.ReportPath,
            "screenshots",
            $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath)!);

        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = screenshotPath,
            FullPage = true
        });

        Logger.Info($"Screenshot saved: {screenshotPath}");
        return screenshotPath;
    }

    public async Task<string> TakeElementScreenshotAsync(ILocator locator, string fileName)
    {
        var screenshotPath = Path.Combine(
            Settings.Reporting.ReportPath,
            "screenshots",
            $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath)!);

        await locator.ScreenshotAsync(new LocatorScreenshotOptions
        {
            Path = screenshotPath
        });

        Logger.Info($"Element screenshot saved: {screenshotPath}");
        return screenshotPath;
    }

    #endregion

    #region Drag and Drop
    protected async Task DragAndDropAsync(ILocator source, ILocator target)
    {
        Logger.Debug($"Performing drag and drop");
        await source.DragToAsync(target, new LocatorDragToOptions
        {
            Timeout = DefaultTimeout
        });
    }

    #endregion

    #region Collections

    protected async Task<IReadOnlyList<ILocator>> GetAllAsync(ILocator locator)
    {
        var count = await locator.CountAsync();
        var elements = new List<ILocator>();

        for (int i = 0; i < count; i++)
        {
            elements.Add(locator.Nth(i));
        }

        return elements;
    }

    protected ILocator GetNth(ILocator locator, int index)
    {
        return locator.Nth(index);
    }

    protected ILocator GetFirst(ILocator locator)
    {
        return locator.First;
    }

    protected ILocator GetLast(ILocator locator)
    {
        return locator.Last;
    }

    protected ILocator FilterByText(ILocator locator, string text, bool hasText = true)
    {
        return hasText
            ? locator.Filter(new() { HasText = text })
            : locator.Filter(new() { HasNotText = text });
    }

    #endregion
}