// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

namespace Demo
{
    public class Localizer : AntdUI.ILocalization
    {
        public string GetLocalizedString(string key)
        {
            switch (key)
            {
                case "Cancel":
                    return "Cancel";
                case "OK":
                    return "OK";
                case "Now":
                    return "Now";
                case "ToDay":
                    return "Today";
                case "NoData":
                    return "No data";

                case "Undo":
                    return "Undo";
                case "Redo":
                    return "Redo";
                case "Cut":
                    return "Cut";
                case "Copy":
                    return "Copy";
                case "Paste":
                    return "Paste";
                case "Delete":
                    return "Delete";
                case "SelectAll":
                    return "SelectAll";

                case "YearFormat":
                    return "yyyy";
                case "MonthFormat":
                    return "MMM";
                case "Mon":
                    return "Mon";
                case "Tue":
                    return "Tue";
                case "Wed":
                    return "Wed";
                case "Thu":
                    return "Thu";
                case "Fri":
                    return "Fri";
                case "Sat":
                    return "Sat";
                case "Sun":
                    return "Sun";

                case "ItemsPerPage":
                    return "Per/Page";

                case "Filter":
                    return "Filter";
                case "Filter.Clean":
                    return "Clean";
                case "Filter.SelectAll":
                    return "(Select All)";
                case "Filter.Blank":
                    return "(Blank)";
                case "Filter.Search":
                    return "Search";

                case "Filter.Equal":
                    return "Equal";
                case "Filter.NotEqual":
                    return "NotEqual";
                case "Filter.Greater":
                    return "Greater";
                case "Filter.Less":
                    return "Less";
                case "Filter.Contain":
                    return "Contain";
                case "Filter.NotContain":
                    return "NotContain";
                case "Filter.None":
                    return "None";
                case "Table.Summary.SUM":
                    return "SUM";
                case "Table.Summary.AVG":
                    return "AVG";
                case "Table.Summary.MIN":
                    return "MIN";
                case "Table.Summary.MAX":
                    return "MAX";
                case "Table.Summary.COUNT":
                    return "COUNT";
                case "Table.Summary.NONE":
                    return "None";

                #region DEMO

                case "Overview.txt_search"://输入关键字搜索...
                    return "Keywords to search";
                case "CopyOK":
                    return "copied";
                case "CopyFailed":
                    return "copy failed";

                case "General":
                    return "General";
                case "Layout":
                    return "Layout";
                case "Navigation":
                    return "Navigation";
                case "DataEntry":
                    return "Data Entry";
                case "DataDisplay":
                    return "Data Display";
                case "Feedback":
                    return "Feedback";
                case "Other":
                    return "Other";

                case "Setting":
                    return "Setting";
                case "AnimationEnabled":
                    return "Animation Enabled";
                case "ShadowEnabled":
                    return "Shadow Enabled";
                case "PopupWindow":
                    return "Popup in the window";
                case "ScrollBarHidden":
                    return "ScrollBar Hidden Style";
                case "TextRenderingHighQuality":
                    return "TextRendering HighQuality";

                case "Previous":
                    return "Previous";
                case "Next":
                    return "Next";
                case "Finish":
                    return "Finish";
                case "Click:":
                    return "Click:";

                //Alert ----------------------------
                case "Alert":
                    return "Alert";
                case "Alert.Description":
                    return "Display warning messages that require attention.";
                case "Alert.divider1":
                    return "More types";
                case "Alert.divider2":
                    return "Description";
                case "Alert.divider3":
                    return "Loop Banner";
                case "Alert.alert14":
                    return "Nike Just Do It";

                //Avatar ----------------------------
                case "Avatar":
                    return "Avatar";
                case "Avatar.Description":
                    return "Used to represent users or things, supporting the display of images, icons, or characters.";
                case "Avatar.avatar5":
                    return "N";

                //Badge ----------------------------
                case "Badge":
                    return "Badge";
                case "Badge.Description":
                    return "Small numerical value or status descriptor for UI elements.";
                case "Badge.divider1":
                    return "Basic";
                case "Badge.divider2":
                    return "More";
                case "Badge.tag1":
                    return "GAMES";

                //Breadcrumb ----------------------------
                case "Breadcrumb":
                    return "Breadcrumb";
                case "Breadcrumb.Description":
                    return "Display the current location within a hierarchy. And allow going back to states higher up in the hierarchy.";

                //Button ----------------------------
                case "Button":
                    return "Button";
                case "Button.Description":
                    return "To trigger an operation.";
                case "Button.Search":
                    return "Search";
                case "Button.dType":
                    return "Color & Type";
                case "Button.dIcon":
                    return "Icon";
                case "Button.dShape":
                    return "Shape";
                case "Button.dLink":
                    return "Link";
                case "Button.dIconPosition":
                    return "IconPosition";
                case "Button.dCombo":
                    return "Combo Button";
                case "Button.dGradient":
                    return "Gradient Button";
                case "Button.dToggle":
                    return "Toggle Button";
                case "Button.dAnimate":
                    return "Animate Button";
                case "Button.dWaveAnimate":
                    return "Wave Animate Button";
                case "Button.b1":
                    return "Static Wave Shadow";
                case "Button.b2":
                case "Button.b3":
                    return "Rainbow Wave Shadow";
                case "Button.b4":
                    return "Long Rainbow Wave Shadow";

                case "ButtonTipAgain":
                    return "Click again for a surprise. 😁";
                case "ButtonTipLoading":
                    return "Here's the loading effect for you. 🌸";
                case "ButtonTipEnabled":
                    return "I've just disabled it now.";
                case "ButtonTipWave":
                    return "Progress loading effect with water waves 🌊";
                case "ButtonTipWaveZero":
                    return "Remove loading circle 💀";
                case "ButtonTipNB":
                    return "Let's try some unconventional moves. 👽";
                case "ButtonThank":
                    return "☺️ Thank you for your patronage! ";

                //FloatButton ----------------------------
                case "FloatButton":
                    return "FloatButton";
                case "FloatButton.1":
                    return "Search for";
                case "FloatButton.2":
                    return "Don't be ridiculous";
                case "FloatButton.3":
                    return "Help me";
                case "FloatButton.4":
                    return "Hopeless";
                case "FloatButton.Arrow":
                    return "Expand";

                //Carousel ----------------------------
                case "Carousel":
                    return "Carousel";
                case "Carousel.Description":
                    return "A set of carousel areas.";

                //Checkbox ----------------------------
                case "Checkbox":
                    return "Checkbox";
                case "Checkbox.Description":
                    return "Collect user's choices.";
                case "Checkbox.divider1":
                    return "Basic";
                case "Checkbox.divider2":
                    return "Custom color";
                case "Checkbox.divider3":
                    return "Linkage";

                //Collapse ----------------------------
                case "Collapse":
                    return "Collapse";
                case "Collapse.Description":
                    return "A content area which can be collapsed and expanded.";
                case "Collapse.divider1":
                    return "Collapse";
                case "Collapse.divider2":
                    return "Borderless";

                //Descriptions ----------------------------
                case "Descriptions":
                    return "Descriptions";
                case "Descriptions.Description":
                    return "Display multiple read-only fields in groups, common in detail pages.";
                case "Descriptions.dBasic":
                    return "Basic";
                case "Descriptions.dBordered":
                    return "Bordered";
                case "Descriptions.dCustomSize":
                    return "Custom Size";
                case "Descriptions.dVertical":
                    return "Vertical";
                case "Descriptions.dVerticalBordered":
                    return "Vertical Bordered";
                case "Descriptions.dWholeRow":
                    return "Whole Row";

                //ColorPicker ----------------------------
                case "ColorPicker":
                    return "ColorPicker";
                case "ColorPicker.Description":
                    return "Used for color selection.";

                //DatePicker ----------------------------
                case "DatePicker":
                    return "DatePicker";
                case "DatePicker.Description":
                    return "To select or input a date.";
                case "DatePicker.divider1":
                    return "Basic";
                case "DatePicker.divider2":
                    return "Range Picker";
                case "DatePicker.divider3":
                    return "Time/Preset";
                case "DatePicker.PlaceholderText":
                    return "Select a date";
                case "DatePicker.PlaceholderS":
                    return "Start date";
                case "DatePicker.PlaceholderE":
                    return "End date";

                //Divider ----------------------------
                case "Divider":
                    return "Divider";
                case "Divider.Description":
                    return "A divider line separates different content.";

                //GridPanel ----------------------------
                case "GridPanel":
                    return "GridPanel";
                case "GridPanel.Description":
                    return "Grid layout container with precise division of areas.";
                case "GridPanel.Prefix":
                    return "Span Attribute";
                case "GridPanel.Describe":
                    return "-The column width attribute is before, and the row height attribute is after; grouping. Each row represents the number of row height attributes corresponding to the number of rows, with spaces separating each number";

                //Splitter ----------------------------
                case "Splitter":
                    return "Splitter";
                case "Splitter.Description":
                    return "Split panels to isolate";
                case "Splitter.dBasic":
                    return "Basic";
                case "Splitter.dControlled":
                    return "Controlled mode";
                case "Splitter.dVertical":
                    return "Vertical";
                case "Splitter.dCollapsible":
                    return "Collapsible";
                case "Splitter.dMulti":
                    return "Multiple panels";
                case "Splitter.dComplex":
                    return "Complex combination";
                case "Splitter.dLazy":
                    return "Lazy";

                //Drawer ----------------------------
                case "Drawer":
                    return "Drawer";
                case "Drawer.Description":
                    return "A panel that slides out from the edge of the screen.";
                case "Drawer.divider1":
                    return "Basic";

                //Dropdown ----------------------------
                case "Dropdown":
                    return "Dropdown";
                case "Dropdown.Description":
                    return "A dropdown list.";
                case "Dropdown.divider1":
                    return "Type";
                case "Dropdown.divider2":
                    return "Placement";
                case "Dropdown.dropdown1":
                    return "Subs menu";

                //Icon ----------------------------
                case "Icon":
                    return "Icon";
                case "Icon.Description":
                    return "Semantic vector graphics.";
                case "Icon.PlaceholderText":
                    return "Search icons here, click icon to copy code";
                case "Outlined": return "Outlined";
                case "Filled": return "Filled";
                case "Icon.Directional": return "Directional Icons";
                case "Icon.Suggested": return "Suggested Icons";
                case "Icon.Editor": return "Editor Icons";
                case "Icon.Data": return "Data Icons";
                case "Icon.Logos": return "Brand and Logos";
                case "Icon.Application": return "Application Icons";

                //Input ----------------------------
                case "Input":
                    return "Input";
                case "Input.Description":
                    return "Through mouse or keyboard input content, it is the most basic form field wrapper.";
                case "Input.Search":
                    return "Search";
                case "Input.divider1":
                    return "Basic";
                case "Input.divider2":
                    return "Pre / Post tab";
                case "Input.divider3":
                    return "Variant";
                case "Input.divider4":
                    return "Multiline";
                case "Input.divider5":
                    return "Password";
                case "Input.divider6":
                    return "Combination";
                case "Input.Code":
                    return "Please enter verification code";
                case "Input.Code2":
                    return "Code: ";
                case "Input.Tao":
                    return "Tao, I like it";
                case "Input.input2":
                case "Input.input14":
                    return "Clear button";
                case "Input.input3":
                    return "Round";
                case "Input.input4":
                    return "Bold border";
                case "Input.input5":
                    return "Please input something";
                case "Input.input13":
                    return "Enter your password";
                case "Input.input10":
                case "Input.input18":
                case "Input.input19":
                    return "input search text";

                //InputNumber ----------------------------
                case "InputNumber":
                    return "InputNumber";
                case "InputNumber.Description":
                    return "Enter a number within certain range with the mouse or keyboard.";
                case "InputNumber.divider1":
                    return "Basic";
                case "InputNumber.input3":
                    return "Enter number";

                //Menu ----------------------------
                case "Menu":
                    return "Menu";
                case "Menu.Description":
                    return "A versatile menu for navigation.";
                case "Menu.dTop":
                    return "Top Navigation";
                case "Menu.dMnemonic":
                    return "Mnemonic (Alt + key)";
                case "Menu.dInline":
                    return "Inline Menu";
                case "Menu.dInlineCollapse":
                    return "Collapsed Inline Menu";
                case "Menu.dVertical":
                    return "Vertical Menu";
                case "Menu.divider1":
                    return "Top Navigation";
                case "Menu.divider2":
                    return "Inline menu";
                case "Menu.divider3":
                    return "Vertical menu";
                case "Menu.expand":
                    return "Expand";
                case "Menu.collapse":
                    return "Collapse";
                case "Menu.flatten":
                    return "Flatten";
                case "Menu.indent":
                    return "Indent";

                //Message ----------------------------
                case "Message":
                    return "Message";
                case "Message.Description":
                    return "Display global messages as feedback in response to user operations.";
                case "Message.divider1":
                    return "More types";
                case "Message.divider2":
                    return "Message with loading indicator";
                case "Message.divider3":
                    return "Concurrent / Replace / Close";
                case "Message.button13":
                    return "Popup 5 messages concurrently";
                case "Message.button9":
                    return "Replace with long text";
                case "Message.button10":
                    return "Replace with short text";
                case "Message.button11":
                    return "Close specified ID";
                case "Message.button12":
                    return "Close all";

                //Modal ----------------------------
                case "Modal":
                    return "Modal";
                case "Modal.Description":
                    return "Display a modal dialog box, providing a title, content area, and action buttons.";
                case "Modal.divider1":
                    return "Basic";

                //Notification ----------------------------
                case "Notification":
                    return "Notification";
                case "Notification.Description":
                    return "Prompt notification message globally.";
                case "Notification.divider1":
                    return "Placement";
                case "Notification.divider2":
                    return "More types";
                case "Notification.divider3":
                    return "Same ID / Close";
                case "Notification.button11":
                    return "Popup with the same ID";
                case "Notification.button12":
                    return "Update content";
                case "Notification.button13":
                    return "Close specified ID";
                case "Notification.button14":
                    return "Close all";
                case "Notification.checkBox1":
                    return "System Sound";

                //PageHeader ----------------------------
                case "PageHeader":
                    return "PageHeader";
                case "PageHeader.Description":
                    return "A header with common actions and design elements built in.";
                case "PageHeader.Type":
                    return "ShowBack";
                case "PageHeader.divider1":
                    return "Basic";
                case "PageHeader.divider2":
                    return "CloseButton";

                //Pagination ----------------------------
                case "Pagination":
                    return "Pagination";
                case "Pagination.Description":
                    return "A long list can be divided into several pages, and only one page will be loaded at a time.";

                //Panel ----------------------------
                case "Panel":
                    return "Panel";
                case "Panel.Description":
                    return "A container for displaying information.";

                //Popover ----------------------------
                case "Popover":
                    return "Popover";
                case "Popover.Description":
                    return "The floating card pops up when clicking/mouse hovering over an element.";
                case "Popover.divider1":
                    return "Basic";
                case "Popover.divider2":
                    return "Placement";
                case "Popover.button1":
                    return "Normal";
                case "Popover.button2":
                    return "Custom Control Content";

                //Preview ----------------------------
                case "Image":
                    return "Image";
                case "Preview":
                    return "Preview";
                case "Preview.Description":
                    return "Picture preview box.";
                case "Preview.divider1":
                    return "Basic";
                case "Preview.button1":
                    return "Single Image";
                case "Preview.button2":
                    return "Multiple Images";
                case "Preview.button3":
                    return "Dynamic Load Images";
                case "Preview.button4":
                    return "Multiple images and Text previews";

                //Progress ----------------------------
                case "Progress":
                    return "Progress";
                case "Progress.Description":
                    return "Display the current progress of the operation.";
                case "Progress.divider1":
                    return "Standard progress bar";
                case "Progress.divider2":
                    return "Circular progress bar";
                case "Progress.divider3":
                    return "Mini size progress bar";
                case "Progress.divider4":
                    return "Responsive circular progress bar";
                case "Progress.divider5":
                    return "Progress bar with steps";

                //Radio ----------------------------
                case "Radio":
                    return "Radio";
                case "Radio.Description":
                    return "Used to select a single state from multiple options.";
                case "Radio.divider1":
                    return "Basic";
                case "Radio.divider2":
                    return "Custom color";
                case "Radio.divider3":
                    return "Linkage";

                //Rate ----------------------------
                case "Rate":
                    return "Rate";
                case "Rate.Description":
                    return "Used for rating operation on something.";
                case "Rate.rate5":
                    return "A";
                case "Rate.rate6":
                    return "NB";

                //Result ----------------------------
                case "Result":
                    return "Result";
                case "Result.Description":
                    return "Used to feedback the processing results of a series of operations.";

                //Segmented ----------------------------
                case "Segmented":
                    return "Segmented";
                case "Segmented.Description":
                    return "Display multiple options and allow users to select a single option.";

                //Select ----------------------------
                case "Select":
                    return "Select";
                case "Select.Description":
                    return "A dropdown menu for displaying choices.";
                case "Select.divider1":
                    return "Basic";
                case "Select.divider2":
                    return "Combination";
                case "Select.divider3":
                    return "More";
                case "Select.select4":
                    return "No text";
                case "Select.select5":
                    return "Show Arrow";
                case "Select.select6":
                case "Select.select7":
                    return "Enter search freely";
                case "Select.select8":
                    return "(Select)";
                case "Select.dBasic":
                    return "Basic";
                case "Select.dSearch":
                    return "Search";
                case "Select.dCombo":
                    return "Combination";
                case "Select.dAffix":
                    return "Prefix & Suffix";
                case "Select.dShape":
                    return "Shapes";
                case "Select.dPlacement":
                    return "Placement";
                case "Select.dMore":
                    return "More";
                case "SelectMultiple.dBasic":
                    return "Multiple";
                case "SelectMultiple.dTag":
                    return "Tag Styles";
                case "SelectMultiple.ph.CheckMode":
                    return "Checkbox mode";
                case "SelectMultiple.ph.Max3":
                    return "Select up to 3";
                case "SelectMultiple.ph.Cascade":
                    return "Cascade menu";
                case "SelectMultiple.ph.CheckCascade":
                    return "Cascade (checkbox)";
                case "SelectMultiple.dCascade":
                    return "Cascade";
                case "SelectMultiple.TagPlaceholder":
                    return "and {0} more";

                //Select 示例文案 ----------------------------
                case "Select.ph.Arrow":
                    return "With arrow";
                case "Select.ph.Select":
                    return "Please select";
                case "Select.ph.List":
                    return "List style";
                case "Select.ph.InputSearch":
                    return "Type to search";
                case "Select.ph.SearchCity":
                    return "Search city";
                case "Select.ph.Disabled":
                    return "Disabled";
                case "Select.ph.ListSearch":
                    return "List search";
                case "Select.ph.City":
                    return "City";
                case "Select.ph.Province":
                    return "Province / Region";
                case "Select.ph.SearchAfterSelect":
                    return "Search after select";
                case "Select.ph.Keyword":
                    return "Keyword";
                case "Select.ph.PrefixIcon":
                    return "Prefix icon";
                case "Select.ph.SuffixIcon":
                    return "Suffix icon";
                case "Select.ph.AffixText":
                    return "Prefix & suffix text";
                case "Select.ph.IconText":
                    return "Icon + text";
                case "Select.ph.ColorPrefix":
                    return "Colored prefix";
                case "Select.ph.OpenMenu":
                    return "Open menu";
                case "Select.ph.ListAutoWidth":
                    return "List / auto width / top-right";
                case "Select.ph.Cascade":
                    return "Cascade menu";
                case "Select.ph.IconOnline":
                    return "Icon / online status";
                case "Select.ph.Max3Radius":
                    return "Max 3 items / rounded";
                case "Select.Affix.Name":
                    return "Name";
                case "Select.Affix.Person":
                    return "person";
                case "Select.Affix.Status":
                    return "Status";
                case "Select.Placement.BL":
                    return "BL Bottom-left";
                case "Select.Placement.B":
                    return "Bottom";
                case "Select.Placement.BR":
                    return "BR Bottom-right";
                case "Select.Placement.TL":
                    return "TL Top-left";
                case "Select.Placement.T":
                    return "Top";
                case "Select.Placement.TR":
                    return "TR Top-right";
                case "Select.City.Beijing":
                    return "Beijing";
                case "Select.City.Shanghai":
                    return "Shanghai";
                case "Select.City.Guangzhou":
                    return "Guangzhou";
                case "Select.City.Shenzhen":
                    return "Shenzhen";
                case "Select.City.Hangzhou":
                    return "Hangzhou";
                case "Select.City.Chengdu":
                    return "Chengdu";
                case "Select.City.Chongqing":
                    return "Chongqing";
                case "Select.City.Wuhan":
                    return "Wuhan";
                case "Select.Province.Guangdong":
                    return "Guangdong";
                case "Select.Province.Zhejiang":
                    return "Zhejiang";
                case "Select.Province.Sichuan":
                    return "Sichuan";

                //TreeSelect ----------------------------
                case "TreeSelect":
                    return "TreeSelect";
                case "TreeSelect.Description":
                    return "A dropdown menu displaying a tree structure.";
                case "TreeSelect.dBasic":
                    return "Basic";
                case "TreeSelect.dLoad":
                    return "Async Load";
                case "TreeSelect.ph.Basic":
                    return "Please select";
                case "TreeSelect.ph.Search":
                    return "Search / filter nodes";
                case "TreeSelect.ph.Load":
                    return "Async load nodes";
                case "TreeSelect.Node.Zhejiang":
                    return "Zhejiang";
                case "TreeSelect.Node.Hangzhou":
                    return "Hangzhou";
                case "TreeSelect.Node.Ningbo":
                    return "Ningbo";
                case "TreeSelect.Node.Jiangsu":
                    return "Jiangsu";
                case "TreeSelect.Node.Nanjing":
                    return "Nanjing";
                case "TreeSelect.Node.Suzhou":
                    return "Suzhou";
                case "TreeSelect.Node.Guangdong":
                    return "Guangdong";
                case "TreeSelect.Node.Guangzhou":
                    return "Guangzhou";
                case "TreeSelect.Node.Shenzhen":
                    return "Shenzhen";

                //TreeSelectMultiple ----------------------------
                case "TreeSelectMultiple.dBasic":
                    return "Multiple";
                case "TreeSelectMultiple.dStrictly":
                    return "CheckStrictly";
                case "TreeSelectMultiple.ph.Basic":
                    return "Please select";
                case "TreeSelectMultiple.ph.Strictly":
                    return "Independent parent-child checks";
                case "TreeSelectMultiple.TagPlaceholder":
                    return "and {0} more";

                //Slider ----------------------------
                case "Slider":
                    return "Slider";
                case "Slider.Description":
                    return "A Slider component for displaying current value and intervals in range.";
                case "Slider.divider1":
                    return "Basic";
                case "Slider.divider2":
                    return "Mark Dot";

                //Steps ----------------------------
                case "Steps":
                    return "Steps";
                case "Steps.Description":
                    return "A navigation bar that guides users through the steps of a task.";
                case "Steps.CurrentCompleted":
                    return "Current Completed";
                case "Steps.CurrentProcessing":
                    return "Current Processing";
                case "Steps.dBasic":
                    return "Basic";
                case "Steps.dError":
                    return "Error";
                case "Steps.dVertical":
                    return "Vertical";
                case "Steps.dIcon":
                    return "Icon";
                case "Steps.dPlacement":
                    return "Placement & Progress";
                case "Steps.dDot":
                    return "Dot";
                case "Steps.dMilestone":
                    return "Milestone";

                //Switch ----------------------------
                case "Switch":
                    return "Switch";
                case "Switch.Description":
                    return "Used to toggle between two states.";

                //Table ----------------------------
                case "Table":
                    return "Table";
                case "Table.Description":
                    return "A table displays rows of data.";
                case "Table.checkFixedHeader":
                    return "FixedHeader";
                case "Table.checkColumnDragSort":
                    return "ColumnDragSort";
                case "Table.checkRowsDragSort":
                    return "RowsDragSort";
                case "Table.checkBordered":
                    return "Bordered";
                case "Table.checkSetRowStyle":
                    return "SetRowStyle";
                case "Table.checkEnableHeaderResizing":
                    return "EnableHeaderResizing";
                case "Table.checkVisibleHeader":
                    return "VisibleHeader";
                case "Table.checkAddressLineBreak":
                    return "AddressLineBreak";
                case "Table.selectEditMode":
                    return "EditMode";
                case "Table.selectEditStyle":
                    return "EditStyle";
                case "Table.selectFocusedStyle":
                    return "FocusedStyle";
                case "Table.checkScrollBarAvoidHeader":
                    return "ScrollBar AvoidHeader";
                case "Table.checkboxFocusNavigation":
                    return "FocusNavigation";
                case "Table.Column.name":
                    return "Name";
                case "Table.Column.checkTitle":
                    return "No Title";
                case "Table.Column.radio":
                    return "Radio";
                case "Table.Column.online":
                    return "Online";
                case "Table.Column.enable":
                    return "Enable";
                case "Table.Column.age":
                    return "Age";
                case "Table.Column.hobby":
                    return "Hobby";
                case "Table.Column.address":
                    return "Address";
                case "Table.Column.date":
                    return "Date";
                case "Table.Column.imgs":
                    return "Imgs";
                case "Table.Column.btns":
                    return "Action";
                case "Table.Data.Name1":
                    return "John Brown";
                case "Table.Data.Name2":
                    return "Jim Green";
                case "Table.Data.Name3":
                    return "Joe Black";
                case "Table.Data.Online.Default":
                    return "Default";
                case "Table.Data.Online":
                    return "Online";
                case "Table.Data.Online.Processing":
                    return "Processing";
                case "Table.Data.Online.Error":
                    return "Error";
                case "Table.Data.Online.Warn":
                    return "Warn";
                case "Table.Data.Address1":
                    return "London, Park Lane no.1";
                case "Table.Data.Address2":
                    return "New York No.1 Lake Park";
                case "Table.Data.Address3":
                    return "London No. 1 Lake Park";
                case "Table.Data.Address4":
                    return "Sydney No. 1 Lake Park";
                case "Table.Data.AddressNum":
                    return "London, Park Lane no.";
                case "Table.Data.Books":
                    return "Books";
                case "Table.Data.Travel":
                    return "Travel";
                case "Table.Data.Social":
                    return "Social";
                case "Table.Data.Sports":
                    return "Sports";
                case "Table.Data.FormatSummary":
                    return "{0} {1} in total";
                case "Table.dBasic":
                    return "Basic";
                case "Table.dSelect":
                    return "Selectable";
                case "Table.dFilter":
                    return "Filter and Sort";
                case "Table.dTree":
                    return "Tree Data";
                case "Table.dFixed":
                    return "Fixed Columns";
                case "Table.dHide":
                    return "Hide Columns";
                case "Table.dEditCell":
                    return "Editable Cell";
                case "Table.dEditRow":
                    return "Editable Row";
                case "Table.dDrag":
                    return "Drag Sort";
                case "Table.dEllipsis":
                    return "Cell Ellipsis";
                case "Table.dMerged":
                    return "Merged Cells";
                case "Table.dStacked":
                    return "Stacked Header";
                case "Table.dSummary":
                    return "Summary";
                case "Table.dFlash":
                    return "Focus Flash Animation";
                case "Table.dVirtual":
                    return "Virtual List";
                case "Table.dMore":
                    return "More";
                case "Table.dBasic.invited":
                    return "Invited";
                case "Table.dBasic.deleted":
                    return "Deleted";
                case "Table.dSelect.checkbox":
                    return "Checkbox";
                case "Table.dSelect.radio":
                    return "Radio";
                case "Table.dSelect.random":
                    return "Random Row";
                case "Table.dSelect.randomInfo":
                    return "Selected row {0}";
                case "Table.dFilter.result":
                    return "Filter Result";
                case "Table.dFilter.count":
                    return "{0} records matched.";
                case "Table.dEditCell.mode":
                    return "Edit Mode";
                case "Table.dEditCell.style":
                    return "Edit Style";
                case "Table.dEditCell.edit":
                    return "Edit";
                case "Table.dEditCell.edited":
                    return "Edited";
                case "Table.dEditCell.hint":
                    return "Click a cell to edit; the action column is read-only.";
                case "Table.dEditRow.add":
                    return "Add Row";
                case "Table.dEditRow.editFirst":
                    return "Edit First Row";
                case "Table.dEditRow.saved":
                    return "Saved";
                case "Table.dEditRow.deleted":
                    return "Deleted";
                case "Table.dEditRow.reject":
                    return "Server validation failed: name cannot be test";
                case "Table.dEditRow.hint":
                    return "Row editing: action column switches to Save / Cancel; name test is rejected.";
                case "Table.dDrag.colDrag":
                    return "Column Drag Sort";
                case "Table.dDrag.rowDrag":
                    return "Row Drag Sort";
                case "Table.dDrag.hint":
                    return "Drag headers to reorder columns; drag the handle to reorder rows.";
                case "Table.dDrag.rowMoved":
                    return "Row order adjusted";
                case "Table.dDrag.colMoved":
                    return "Column order adjusted";
                case "Table.dEllipsis.ellipsis":
                    return "Auto Ellipsis";
                case "Table.dEllipsis.lineBreak":
                    return "Line Break";
                case "Table.dEllipsis.showTip":
                    return "Tooltip";
                case "Table.dEllipsis.hint":
                    return "Content exceeding column width is ellipsized; hover to see full text.";
                case "Table.dStacked.hint":
                    return "StackedHeaderRows combines multiple columns into grouped headers.";
                case "Table.dStacked.group1":
                    return "Group One";
                case "Table.dStacked.group2":
                    return "Group Two";
                case "Table.dSummary.custom":
                    return "Custom Summary";
                case "Table.dSummary.customFormat":
                    return "After 2000: {0:0} items";
                case "Table.dSummary.hint":
                    return "Enable custom summary to switch summary types from the header menu; selected rows can be summarized alone.";
                case "Table.dFlash.style":
                    return "Select animation";
                case "Table.dFlash.default":
                    return "Default flash (basic)";
                case "Table.dFlash.pulse":
                    return "Pulse border";
                case "Table.dFlash.ripple":
                    return "Ripple spread";
                case "Table.dFlash.sweep":
                    return "Highlight sweep";
                case "Table.dFlash.tint":
                    return "Background tint";
                case "Table.dFlash.spotlight":
                    return "Custom: Spotlight";
                case "Table.dFlash.highlight":
                    return "Highlight Random Row";
                case "Table.dFlash.hint":
                    return "Use RowFlashAnimation for focus animation; click to highlight a random row.";
                case "Table.dFlash.dept1":
                    return "R&D";
                case "Table.dFlash.dept2":
                    return "Design";
                case "Table.dFlash.dept3":
                    return "Product";
                case "Table.dFlash.dept4":
                    return "Operations";
                case "Table.dFlash.dept5":
                    return "Marketing";
                case "Table.dVirtual.treeOn":
                    return "Tree Mode";
                case "Table.dVirtual.treeOff":
                    return "Flat Mode";
                case "Table.dVirtual.count":
                    return "{0} rows";
                case "Table.dVirtual.hint":
                    return "VirtualMode renders only visible rows; switch between flat and tree modes.";
                case "Table.Column.tags":
                    return "Tags";
                case "Table.Column.action":
                    return "Action";
                case "Table.Column.column1":
                    return "Column 1";
                case "Table.Column.column2":
                    return "Column 2";
                case "Table.Column.column3":
                    return "Column 3";
                case "Table.Column.column4":
                    return "Column 4";
                case "Table.Column.column5":
                    return "Column 5";
                case "Table.Column.column6":
                    return "Column 6";
                case "Table.Column.column7":
                    return "Column 7";
                case "Table.Column.column8":
                    return "Column 8";
                case "Table.Column.company":
                    return "Company";
                case "Table.Column.email":
                    return "Email";
                case "Table.Column.phone":
                    return "Phone";
                case "Table.Column.city":
                    return "City";
                case "Table.Column.country":
                    return "Country";
                case "Table.Column.id":
                    return "ID";
                case "Table.Column.salary":
                    return "Salary";
                case "Table.Column.description":
                    return "Description";
                case "Table.Column.remark":
                    return "Remark";
                case "Table.Column.dept":
                    return "Department";
                case "Table.Column.score":
                    return "Score";
                case "Table.Column.status":
                    return "Status";

                //Tabs ----------------------------
                case "Tabs":
                    return "Tabs";
                case "Tabs.Description":
                    return "Tabs make it easy to explore and switch between different views.";
                case "Tabs.divider1":
                    return "Basic";
                case "Tabs.divider2":
                    return "Card style";
                case "Tabs.divider3":
                    return "Center position";

                //Tag ----------------------------
                case "Tag":
                    return "Tag";
                case "Tag.Description":
                    return "Used for marking and categorization.";
                case "Tag.divider1":
                    return "Basic";
                case "Tag.divider2":
                    return "Colorful Tag";
                case "Tag.divider3":
                    return "Icon";
                case "Tag.tag16":
                    return "Custom Icon";

                //Timeline ----------------------------
                case "Timeline":
                    return "Timeline";
                case "Timeline.Description":
                    return "Vertical display timeline.";

                //TimePicker ----------------------------
                case "TimePicker":
                    return "TimePicker";
                case "TimePicker.Description":
                    return "To select/input a time.";
                case "TimePicker.divider1":
                    return "Basic";

                //Tooltip ----------------------------
                case "Tooltip":
                    return "Tooltip";
                case "Tooltip.Description":
                    return "Simple text popup box.";
                case "Tooltip.divider1":
                    return "Basic";
                case "Tooltip.divider2":
                    return "Placement";
                case "Tooltip.label4":
                    return "Simplest usage";

                //Tour ----------------------------
                case "Tour":
                    return "Tour";
                case "Tour.Description":
                    return "A popup component for guiding users through a product.";

                //Tree ----------------------------
                case "Tree":
                    return "Tree";
                case "Tree.Description":
                    return "Multiple-level structure list.";
                case "Tree.Loading":
                    return "Load animation, click pause";

                //VirtualPanel ----------------------------
                case "VirtualPanel":
                    return "VirtualPanel";
                case "VirtualPanel.Description":
                    return "Layout container detached from Winform framework.";
                case "VirtualPanel.checkbox1":
                    return "Waterfall";

                //Calendar ----------------------------
                case "Calendar":
                    return "Calendar";
                case "Calendar.Description":
                    return "A container that displays data in calendar form.";
                case "Calendar.divider1":
                    return "Basic";

                //ContextMenuStrip ----------------------------
                case "ContextMenuStrip":
                    return "ContextMenuStrip";
                case "ContextMenuStrip.Description":
                    return "Right click on the current page at will";

                //Battery ----------------------------
                case "Battery":
                    return "Battery";
                case "Battery.Description":
                    return "Display device battery level.";
                case "Battery.Add":
                    return "Power up";
                case "Battery.Subtract":
                    return "Reduce";
                case "Battery.divider1":
                    return "Basic";
                case "Battery.divider2":
                    return "No text";
                case "Battery.divider3":
                    return "Point size";

                //Signal ----------------------------
                case "Signal":
                    return "Signal";
                case "Signal.Description":
                    return "Display device signals.";
                case "Signal.Add":
                    return "Add";
                case "Signal.Subtract":
                    return "Subtract";
                case "Signal.divider1":
                    return "Basic";
                case "Signal.divider2":
                    return "Line style";
                case "Signal.divider3":
                    return "Loading";

                //Spin ----------------------------
                case "Spin":
                    return "Spin";
                case "Spin.Description":
                    return "Used for the loading status of a page or a block.";
                case "Spin.divider1":
                    return "Direct use";
                case "Spin.divider2":
                    return "Display Text";
                case "Spin.divider3":
                    return "Basic";
                case "Spin.btnPanel":
                    return "Current container";
                case "Spin.btnControl":
                    return "Control above";
                case "Spin.btnWindow":
                    return "Entire window";
                case "Spin.buttonError":
                    return "Error callback";

                //Shield ----------------------------
                case "Shield":
                    return "Shield";
                case "Shield.Description":
                    return "Concise, consistent, and legible badges.";
                case "Shield.qq":
                    return "QQ Group";

                //Watermark ----------------------------
                case "Watermark":
                    return "Watermark";
                case "Watermark.Description":
                    return "Add specific text or patterns to the page.";
                case "Watermark.lblContent":
                    return "Watermark content:";
                case "Watermark.lblSub":
                    return "Sub content:";
                case "Watermark.lblForeColor":
                    return "Watermark color:";
                case "Watermark.lblOpacity":
                    return "Opacity:";
                case "Watermark.lblRotate":
                    return "Rotation angle:";
                case "Watermark.lblGap":
                    return "Gap:";

                case "Watermark.btnForm":
                    return "Window watermark";
                case "Watermark.btnFormError":
                    return "Error occurred while creating form watermark:";
                case "Watermark.btnFormFailed":
                    return "Form watermark creation failed";
                case "Watermark.btnFormOK":
                    return "Form watermark created successfully!";

                case "Watermark.btnPanel":
                    return "Panel watermark";
                case "Watermark.btnPanelError":
                    return "Error occurred while creating panel watermark:";
                case "Watermark.btnPanelFailed":
                    return "Panel watermark creation failed";
                case "Watermark.btnPanelOK":
                    return "Panel watermark created successfully!";

                case "Watermark.btnClear":
                    return "Clear watermark";

                case "Transfer":
                    return "Transfer";
                case "Transfer.Description":
                    return "Double column transfer choice box.";
                case "Transfer.One":
                    return "One Way";
                case "Transfer.Reload":
                    return "Reload";
                case "Transfer.Items":
                    return " items";
                case "Transfer.Content":
                    return "content";
                case "Transfer.Option":
                    return "option";
                case "Transfer.Source":
                    return "Source";
                case "Transfer.Target":
                    return "Target";
                case "Transfer.SourceT":
                    return "Source: ";
                case "Transfer.TargetT":
                    return "Target: ";
                case "Transfer.search":
                    return "Search here";

                //Chart ----------------------------
                case "Chart":
                    return "Chart";
                case "Chart.Description":
                    return "Visual chart library.";

                //HyperlinkLabel ----------------------------
                case "HyperlinkLabel":
                    return "HyperlinkLabel";
                case "HyperlinkLabel.Description":
                    return "Hyperlink text<a>";
                case "HyperlinkLabel.divider1":
                    return "Basic";
                case "HyperlinkLabel.divider2":
                    return "Center alignment";
                case "HyperlinkLabel.divider3":
                    return "Link with badge";
                case "HyperlinkLabel.divider4":
                    return "Custom Style";
                case "HyperlinkLabel.divider5":
                    return "Multiple links";

                #endregion

                case "Loading":
                    return "LOADING";
                case "Processing":
                    return "Processing";
                case "Loading2":
                    return "Loading in progress...";
                case "PleaseWait":
                    return "Please be patient and wait";

                case "smileys emotion":
                    return "Smileys & Emotion";
                case "people body":
                    return "People & Body";
                case "animals nature":
                    return "Animals & Nature";
                case "food drink":
                    return "Food & Drink";
                case "travel places":
                    return "Travel & Places";
                case "activities":
                    return "Activities";
                case "objects":
                    return "Objects";
                case "symbols":
                    return "Symbols";
                case "flags":
                    return "Flags";

                default:
                    System.Diagnostics.Debug.WriteLine(key);
                    return null;
            }
        }
    }
}