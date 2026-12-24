#nullable enable
using Upmc.Automation.Playwright.Base;
using Upmc.Automation.Playwright.Enums;

// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Playwright.Extensions;

/// <summary>
/// Provides extension methods for Playwright <see cref="ILocator"/> objects to simplify and standardize element selection, interaction, and value retrieval for automated UI testing.
/// </summary>
public static class ILocatorExtensions
{
    extension(ILocator locator)
    {
        /// <summary>
        /// Clicks the specified element and waits for the page to load, optionally sending a "Tab" key and waiting for locator state.
        /// </summary>
        /// <param name="options">Options for the click action, including waiting and sending tab.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Click(ClickOptions? options = null)
        {
            options ??= new ClickOptions
            {
                WaitingOptions = WaitingOptions.WaitForLocatorState
            };
            try
            {
                await locator.ClickAsync(options.Options);

                if (options.WaitingOptions.HasFlag(WaitingOptions.WaitForLocatorState))
                {
                    await locator.Page.WaitForLocatorState(locator, WaitForSelectorState.Visible);
                }

                if (options.SendTab)
                {
                    await locator.PressAsync("Tab");
                }
            } catch (Exception e)
            {
                var errorMessage = new StringBuilder();
                errorMessage.AppendLine("Unable to Click");
                errorMessage.AppendLine($"Element: {locator.ToString()}");
                throw new TestException(errorMessage.ToString(), e);
            }
        }

        /// <summary>
        /// Fills the input element with the specified text, using the provided options.
        /// If the initial fill fails, attempts to fill using the input XPath.
        /// </summary>
        /// <param name="text">The text to fill into the element.</param>
        /// <param name="options">Options for the fill action, including waiting and sending tab.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Fill(
            string text,
            FillOptions? options = null)
        {
            options ??= new FillOptions
            {
                WaitingOptions = WaitingOptions.WaitForLocatorState
            };
            try
            {
                await TryFill(locator, text, options);
            } catch (Exception)
            {
                try
                {
                    await TryFill(locator.Locator(Constants.InputXPath), text, options);
                } catch (Exception e)
                {
                    var errorMessage = new StringBuilder();
                    errorMessage.AppendLine("Unable to fill");
                    errorMessage.AppendLine($"Element: {locator.ToString()}");
                    errorMessage.AppendLine(e.Message);
                    throw new TestException(errorMessage.ToString());
                }
            }
        }

        /// <summary>
        /// Clears the value of the input element and fills it with the specified text, using the provided options.
        /// If the initial clear and fill fails, attempts to clear and fill using the input XPath.
        /// </summary>
        /// <param name="text">The text to fill into the element.</param>
        /// <param name="options">Options for the fill action, including waiting and sending tab.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task ClearAndFill(string text,
            FillOptions? options = null)
        {
            options ??= new FillOptions
            {
                WaitingOptions = WaitingOptions.WaitForLocatorState
            };
            try
            {
                await TryClearAndFill(locator, text, options);
            } catch (Exception)
            {
                await TryClearAndFill(locator.Locator(Constants.InputXPath), text, options);
            }
        }

        /// <summary>
        /// Uploads a file to the specified element using the file chooser dialog.
        /// </summary>
        /// <param name="page">The Playwright page instance.</param>
        /// <param name="file">The path to the file to upload.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UploadFile(IPage page, string file)
        {
            var fileChooser = await page.RunAndWaitForFileChooserAsync(async () =>
            {
                await locator.ClickAsync();
            });
            await fileChooser.SetFilesAsync(file);
        }

        /// <summary>
        /// Clicks the first element in the locator collection.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task ClickFirst()
        {
            await locator.First.ClickAsync();
        }

        /// <summary>
        /// Clicks the nth element in the locator collection.
        /// </summary>
        /// <param name="index">The zero-based index of the element to click.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task ClickNth(int index)
        {
            await locator.Nth(index).ClickAsync();
        }

        /// <summary>
        /// Retrieves all relevant values from a web element asynchronously and returns them in an <see cref="ElementValues"/> object.
        /// </summary>
        /// <param name="trimValues">If true, trims whitespace from the retrieved values.</param>
        /// <returns>An <see cref="ElementValues"/> object containing all retrieved values.</returns>
        public async Task<ElementValues> GetAllValues(bool trimValues = false)
        {
            IReadOnlyList<string> allTextContentsAsync;
            IReadOnlyList<string> allInnerTextsAsync;
            string inputValueAsync;
            string innerTextAsync;
            string textContentAsync;

            try
            {
                allTextContentsAsync = await locator.AllTextContentsAsync();
            } catch (Exception)
            {
                allTextContentsAsync = [""];
            }

            try
            {
                allInnerTextsAsync = await locator.AllInnerTextsAsync();
            } catch (Exception)
            {
                allInnerTextsAsync = [""];
            }

            try
            {
                inputValueAsync = await locator.InputValueAsync();
            } catch (Exception)
            {
                inputValueAsync = "";
            }

            try
            {
                innerTextAsync = await locator.InnerTextAsync();
            } catch (Exception)
            {
                innerTextAsync = "";
            }

            try
            {
                textContentAsync = (await locator.TextContentAsync())!;
            } catch (Exception)
            {
                textContentAsync = "";
            }

            if (!trimValues)
            {
                return new ElementValues
                {
                    AllTextContentsAsync = allTextContentsAsync,
                    AllInnerTextsAsync = allInnerTextsAsync,
                    InputValueAsync = inputValueAsync,
                    InnerTextAsync = innerTextAsync,
                    TextContentAsync = textContentAsync,
                    ElementLocator = locator
                };
            }

            inputValueAsync = inputValueAsync.Trim();
            innerTextAsync = innerTextAsync.Trim();
            textContentAsync = textContentAsync.Trim();

            return new ElementValues
            {
                AllTextContentsAsync = allTextContentsAsync,
                AllInnerTextsAsync = allInnerTextsAsync,
                InputValueAsync = inputValueAsync,
                InnerTextAsync = innerTextAsync,
                TextContentAsync = textContentAsync,
                ElementLocator = locator
            };
        }

        /// <summary>
        /// Attempts to fill a specified web element with text using the provided options.
        /// </summary>
        /// <param name="text">The text to fill into the element.</param>
        /// <param name="options">Options for the fill action, including waiting and sending tab.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task TryFill(string text, FillOptions? options = null)
        {
            options ??= new FillOptions
            {
                WaitingOptions = WaitingOptions.WaitForLocatorState
            };

            await locator.FillAsync(text, options.Options);
            if (options.WaitingOptions.HasFlag(WaitingOptions.WaitForLocatorState))
            {
                await locator.Page.WaitForLocatorState(locator, WaitForSelectorState.Visible);
            }

            if (options.SendTab)
            {
                await locator.PressAsync("Tab");
            }
        }

        /// <summary>
        /// Attempts to clear the content of a web element and then fill it with the specified text using the provided options.
        /// </summary>
        /// <param name="text">The text to fill into the element.</param>
        /// <param name="options">Options for the fill action, including waiting and sending tab.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task TryClearAndFill(string text, FillOptions options)
        {
            await locator.ClearAsync();
            await locator.FillAsync(text, options.Options);
        }

        /// <summary>
        /// Gets the Button from Locator based on NTH
        /// </summary>
        /// <param name="nth"></param>
        /// <returns></returns>
        public ILocator GetLocatorButton(int nth = 0)
        {
            return locator.GetLocatorByNode("button", nth);
        }

        /// <summary>
        /// Gets the Input from Locator based on NTH
        /// </summary>
        /// <param name="nth"></param>
        /// <returns></returns>
        public ILocator GetLocatorInput(int nth = 0)
        {
            return locator.GetLocatorByNode("input", nth);
        }

        /// <summary>
        /// Gets the Locator by Node based on NTH
        /// </summary>
        /// <param name="node"></param>
        /// <param name="nth"></param>
        /// <returns></returns>
        public ILocator GetLocatorByNode(string node, int nth = 0)
        {
            return locator.Locator($"xpath=.//{node}").Nth(nth).First;
        }

        /// <summary>
        /// Gets the Locator based on Attribute and NTH
        /// </summary>
        /// <param name="attributeValue"></param>
        /// <param name="nth"></param>
        /// <param name="node"></param>
        /// <param name="attribute"></param>
        /// <returns></returns>
        public ILocator GetLocatorByAttribute(string node, string attribute, string attributeValue, int nth = 0)
        {
            return locator.Locator($"xpath=.//{node}[@{attribute} = '{attributeValue}']").Nth(nth).First;
        }

        /// <summary>
        /// Gets the Alert locator by role.
        /// </summary>
        public ILocator GetAlert(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Alert, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Alertdialog locator by role.
        /// </summary>
        public ILocator GetAlertdialog(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Alertdialog, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Application locator by role.
        /// </summary>
        public ILocator GetApplication(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Application, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Article locator by role.
        /// </summary>
        public ILocator GetArticle(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Article, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Banner locator by role.
        /// </summary>
        public ILocator GetBanner(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Banner, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Blockquote locator by role.
        /// </summary>
        public ILocator GetBlockquote(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Blockquote, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Button locator by role.
        /// </summary>
        public ILocator GetButton(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Button, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Caption locator by role.
        /// </summary>
        public ILocator GetCaption(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Caption, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Cell locator by role.
        /// </summary>
        public ILocator GetCell(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Cell, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Checkbox locator by role.
        /// </summary>
        public ILocator GetCheckbox(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Checkbox, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Code locator by role.
        /// </summary>
        public ILocator GetCode(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Code, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Columnheader locator by role.
        /// </summary>
        public ILocator GetColumnheader(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Columnheader, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Combobox locator by role.
        /// </summary>
        public ILocator GetCombobox(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Combobox, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Complementary locator by role.
        /// </summary>
        public ILocator GetComplementary(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Complementary, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Contentinfo locator by role.
        /// </summary>
        public ILocator GetContentinfo(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Contentinfo, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Definition locator by role.
        /// </summary>
        public ILocator GetDefinition(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Definition, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Deletion locator by role.
        /// </summary>
        public ILocator GetDeletion(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Deletion, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Dialog locator by role.
        /// </summary>
        public ILocator GetDialog(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Dialog, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Directory locator by role.
        /// </summary>
        public ILocator GetDirectory(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Directory, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Document locator by role.
        /// </summary>
        public ILocator GetDocument(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Document, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Emphasis locator by role.
        /// </summary>
        public ILocator GetEmphasis(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Emphasis, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Feed locator by role.
        /// </summary>
        public ILocator GetFeed(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Feed, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Figure locator by role.
        /// </summary>
        public ILocator GetFigure(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Figure, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Form locator by role.
        /// </summary>
        public ILocator GetForm(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Form, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Generic locator by role.
        /// </summary>
        public ILocator GetGeneric(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Generic, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Grid locator by role.
        /// </summary>
        public ILocator GetGrid(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Grid, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Gridcell locator by role.
        /// </summary>
        public ILocator GetGridcell(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Gridcell, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Group locator by role.
        /// </summary>
        public ILocator GetGroup(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Group, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Heading locator by role.
        /// </summary>
        public ILocator GetHeading(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Heading, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Img locator by role.
        /// </summary>
        public ILocator GetImg(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Img, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Insertion locator by role.
        /// </summary>
        public ILocator GetInsertion(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Insertion, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Link locator by role.
        /// </summary>
        public ILocator GetLink(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Link, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the List locator by role.
        /// </summary>
        public ILocator GetList(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.List, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Listbox locator by role.
        /// </summary>
        public ILocator GetListbox(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Listbox, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Listitem locator by role.
        /// </summary>
        public ILocator GetListitem(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Listitem, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Log locator by role.
        /// </summary>
        public ILocator GetLog(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Log, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Main locator by role.
        /// </summary>
        public ILocator GetMain(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Main, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Marquee locator by role.
        /// </summary>
        public ILocator GetMarquee(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Marquee, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Math locator by role.
        /// </summary>
        public ILocator GetMath(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Math, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Meter locator by role.
        /// </summary>
        public ILocator GetMeter(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Meter, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Menu locator by role.
        /// </summary>
        public ILocator GetMenu(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Menu, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Menubar locator by role.
        /// </summary>
        public ILocator GetMenubar(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Menubar, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Menuitem locator by role.
        /// </summary>
        public ILocator GetMenuitem(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Menuitem, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Menuitemcheckbox locator by role.
        /// </summary>
        public ILocator GetMenuitemcheckbox(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Menuitemcheckbox, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Menuitemradio locator by role.
        /// </summary>
        public ILocator GetMenuitemradio(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Menuitemradio, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Navigation locator by role.
        /// </summary>
        public ILocator GetNavigation(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Navigation, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the None locator by role.
        /// </summary>
        public ILocator GetNone(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.None, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Note locator by role.
        /// </summary>
        public ILocator GetNote(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Note, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Option locator by role.
        /// </summary>
        public ILocator GetOption(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Option, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Paragraph locator by role.
        /// </summary>
        public ILocator GetParagraph(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Paragraph, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Presentation locator by role.
        /// </summary>
        public ILocator GetPresentation(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Presentation, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Progressbar locator by role.
        /// </summary>
        public ILocator GetProgressbar(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Progressbar, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Radio locator by role.
        /// </summary>
        public ILocator GetRadio(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Radio, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Radiogroup locator by role.
        /// </summary>
        public ILocator GetRadiogroup(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Radiogroup, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Region locator by role.
        /// </summary>
        public ILocator GetRegion(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Region, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Row locator by role.
        /// </summary>
        public ILocator GetRow(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Row, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Rowgroup locator by role.
        /// </summary>
        public ILocator GetRowgroup(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Rowgroup, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Rowheader locator by role.
        /// </summary>
        public ILocator GetRowheader(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Rowheader, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Scrollbar locator by role.
        /// </summary>
        public ILocator GetScrollbar(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Scrollbar, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Search locator by role.
        /// </summary>
        public ILocator GetSearch(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Search, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Searchbox locator by role.
        /// </summary>
        public ILocator GetSearchbox(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Searchbox, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Separator locator by role.
        /// </summary>
        public ILocator GetSeparator(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Separator, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Slider locator by role.
        /// </summary>
        public ILocator GetSlider(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Slider, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Spinbutton locator by role.
        /// </summary>
        public ILocator GetSpinbutton(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Spinbutton, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Status locator by role.
        /// </summary>
        public ILocator GetStatus(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Status, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Strong locator by role.
        /// </summary>
        public ILocator GetStrong(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Strong, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Subscript locator by role.
        /// </summary>
        public ILocator GetSubscript(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Subscript, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Superscript locator by role.
        /// </summary>
        public ILocator GetSuperscript(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Superscript, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Switch locator by role.
        /// </summary>
        public ILocator GetSwitch(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Switch, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Tab locator by role.
        /// </summary>
        public ILocator GetTab(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Tab, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Table locator by role.
        /// </summary>
        public ILocator GetTable(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Table, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Tablist locator by role.
        /// </summary>
        public ILocator GetTablist(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Tablist, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Tabpanel locator by role.
        /// </summary>
        public ILocator GetTabpanel(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Tabpanel, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Term locator by role.
        /// </summary>
        public ILocator GetTerm(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Term, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Textbox locator by role.
        /// </summary>
        public ILocator GetTextbox(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Textbox, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Time locator by role.
        /// </summary>
        public ILocator GetTime(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Time, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Timer locator by role.
        /// </summary>
        public ILocator GetTimer(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Timer, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Toolbar locator by role.
        /// </summary>
        public ILocator GetToolbar(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Toolbar, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Tooltip locator by role.
        /// </summary>
        public ILocator GetTooltip(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Tooltip, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Tree locator by role.
        /// </summary>
        public ILocator GetTree(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Tree, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Treegrid locator by role.
        /// </summary>
        public ILocator GetTreegrid(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Treegrid, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the Treeitem locator by role.
        /// </summary>
        public ILocator GetTreeitem(int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return GetLocatorRole(locator, AriaRole.Treeitem, nth, getByRoleOptions);
        }

        /// <summary>
        /// Gets the locator by specified role and nth index.
        /// </summary>
        public ILocator GetLocatorRole(AriaRole role, int nth = 0, LocatorGetByRoleOptions? getByRoleOptions = null)
        {
            return nth < 1 ? locator.GetByRole(role, getByRoleOptions).First : locator.GetByRole(AriaRole.Checkbox, getByRoleOptions).Nth(nth);
        }

        /// <summary>
        /// Returns a locator for an element matching the specified HTML attribute and value.
        /// Equivalent to the CSS selector <c>[attribute="value"]</c>.
        /// </summary>
        /// <param name="attribute">The HTML attribute name to match (e.g., <c>data-testid</c>, <c>aria-label</c>).</param>
        /// <param name="selector">The expected value of the attribute.</param>
        /// <param name="nth">Zero-based index of the matching element to return when multiple matches exist. Defaults to <c>0</c>.</param>
        /// <returns>An <see cref="ILocator"/> scoped to the matched element.</returns>
        public ILocator LocatorByAttributeValue(
            string attribute,
            string selector,
            int nth = 0)
        {
            return locator.Locator($"[{attribute}=\"{selector}\"]").Nth(nth);
        }
    }
}