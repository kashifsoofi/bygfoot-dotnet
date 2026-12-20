using Gtk;

namespace Bygfoot.Cli;

/// <summary>
/// Startup window of the game. It is shown before a game is started and lets
/// the user choose the country, team, league and username.
/// Corresponds to the C function create_window_startup and the widget
/// "window_startup" of the bygfoot_misc.glade support file, which has been
/// converted into the GTK4 builder UI file startup.ui.
/// </summary>
[GObject.Subclass<Gtk.Window>(qualifiedName: nameof(StartupWindow))]
[Gtk.Template<Gtk.AssemblyResource>("startup.ui")]
public partial class StartupWindow
{
    [Gtk.Connect("button_add_player")]
    private Gtk.Button _buttonAddPlayer;

    [Gtk.Connect("team_selection_ok")]
    private Gtk.Button _teamSelectionOk;

    [Gtk.Connect("button_team_selection_back")]
    private Gtk.Button _buttonTeamSelectionBack;

    [Gtk.Connect("team_selection_cancel")]
    private Gtk.Button _teamSelectionCancel;

    [Gtk.Connect("combo_country")]
    private Gtk.DropDown _comboCountry;

    [Gtk.Connect("combobox_start_league")]
    private Gtk.DropDown _comboBoxStartLeague;

    [Gtk.Connect("entry_player_name")]
    private Gtk.Entry _entryPlayerName;

    [Gtk.Connect("radiobutton_team_def_load")]
    private Gtk.CheckButton _radioButtonTeamDefLoad;

    [Gtk.Connect("radiobutton_team_def_names")]
    private Gtk.CheckButton _radioButtonTeamDefNames;

    [Gtk.Connect("checkbutton_randomise_teams")]
    private Gtk.CheckButton _checkbuttonRandomiseTeams;

    [Gtk.Connect("treeview_users")]
    private Gtk.ListView _treeViewUsers;

    [Gtk.Connect("treeview_startup")]
    private Gtk.ListView _treeViewStartup;

    partial void Initialize()
    {
        DefaultWidth = 550;
        DefaultHeight = 600;
        Modal = true;

        Variables.Window.Startup = this;

        OnCloseRequest += OnWindowCloseRequest;

        _buttonAddPlayer.OnClicked += OnButtonAddPlayerClicked;
        _teamSelectionOk.OnClicked += OnTeamSelectionOkClicked;
        _buttonTeamSelectionBack.OnClicked += OnButtonTeamSelectionBackClicked;
        _teamSelectionCancel.OnClicked += OnTeamSelectionCancelClicked;
        // C: the combo's "changed" signal. The country dropdown's selection
        // change is observed through its "selected" property (see
        // PopulateComboCountry).
        _entryPlayerName.OnActivate += OnEntryPlayerNameActivate;

        // C: the two tree views of the startup window.
        Gtk.SignalListItemFactory usersFactory = Gtk.SignalListItemFactory.New();
        usersFactory.OnSetup += OnSetupUserItem;
        usersFactory.OnBind += OnBindUserItem;
        _treeViewUsers.SetFactory(usersFactory);
        _treeViewUsers.SetSingleClickActivate(true);
        _treeViewUsers.OnActivate += OnTreeViewUsersActivate;

        Gtk.SignalListItemFactory teamFactory = Gtk.SignalListItemFactory.New();
        teamFactory.OnSetup += OnSetupTeamItem;
        teamFactory.OnBind += OnBindTeamItem;
        _treeViewStartup.SetFactory(teamFactory);

        // C: treeview_show_users(treeview_users) and
        //    treeview_show_team_list(treeview_startup, FALSE, FALSE).
        ShowUsers();
        ShowTeamList();

        Show();
    }

    /// <summary>
    /// The window was asked to be closed (GTK4 equivalent of the former
    /// "delete_event" signal of GTK3). Corresponds to the C handler
    /// on_team_selection_cancel_clicked of the delete_event signal, which
    /// exits the program.
    /// </summary>
    private bool OnWindowCloseRequest(Gtk.Window sender, EventArgs args)
    {
        // C: main_exit_program(EXIT_OK, NULL);
        Main.MainExitProgram(Bygfoot.ExitCode.Ok, null);

        // C: return TRUE - the event is handled, so the default handler
        // does not close the window (the program is exiting anyway).
        return true;
    }

    /// <summary>
    /// The "Add user" button was clicked. Corresponds to the C function
    /// misc_callback_add_player (src/misc_callback_func.c).
    /// </summary>
    private void OnButtonAddPlayerClicked(Button sender, EventArgs args)
    {
        Debug.DebugPrintMessage("misc_callback_add_player\n");

        // C: const gchar *player_name = gtk_entry_get_text(entry_player_name);
        string? playerName = _entryPlayerName.GetText();

        // C: User new_user = user_new();
        User newUser = User.New();

        // C: if (strlen(player_name) > 0) misc_string_assign(&new_user.name, player_name);
        if (playerName.Length > 0)
            newUser.Name = playerName;

        // C: gtk_entry_set_text(entry_player_name, "");
        _entryPlayerName.SetText(string.Empty);

        // C: Team *tm = (Team*)treeview_helper_get_pointer(treeview_startup, 2);
        // GTK4: the selected row of the team list is the TeamListItem of the
        // SingleSelection model behind _treeViewStartup.
        Team? tm = null;
        if (_treeViewStartup.Model is Gtk.SingleSelection selection &&
            selection.SelectedItem is TeamListItem teamItem)
            tm = teamItem.Team;
        if (tm is null)
            return;

        // C: new_user.tm = tm;
        //     new_user.team_id = tm->id;
        newUser.Team = tm;
        newUser.TeamId = tm.Id;

        // C: gint start_league = gtk_combo_box_get_active(combo_leagues);
        //     new_user.scout = (start_league == 0 || tm->clid == lig(start_league - 1).id)
        //                           ? -1 : start_league - 1;
        int startLeague = (int)_comboBoxStartLeague.Selected;
        if (startLeague < 0 || startLeague > Variables.Country.Leagues.Count)
            startLeague = 0;
        newUser.Scout = (startLeague == 0 || tm.Clid == Bygfoot.GetLeague(startLeague - 1).Id)
            ? -1 : startLeague - 1;

        // C: g_array_append_val(users, new_user);
        Variables.Users.Add(newUser);

        // C: treeview_show_users(treeview_users) and
        //    treeview_show_team_list(treeview_startup, FALSE, FALSE).
        ShowUsers();
        ShowTeamList();

        // C: gtk_combo_box_set_active(combo_leagues, 0); - GtkDropDown resets
        // its selection through the "selected" property.
        _comboBoxStartLeague.SetSelected(0);

        if (Variables.Users.Count == 1)
        {
            _teamSelectionOk.Sensitive = true;
            _comboCountry.Sensitive = false;
        }
    }

    /// <summary>
    /// The "Start" button was clicked. Corresponds to the C function
    /// misc_callback_start_game (src/misc_callback_func.c), which starts
    /// a new game after users and teams are selected.
    /// </summary>
    private void OnTeamSelectionOkClicked(Button sender, EventArgs args)
    {
        Debug.DebugPrintMessage("misc_callback_start_game\n");

        // C: if (gtk_toggle_button_get_active(checkbutton_randomise_teams))
        //        opt_set_int("int_opt_randomise_teams", 1);
        if (_checkbuttonRandomiseTeams.Active)
            OptionHelper.OptSetInt("int_opt_randomise_teams", 1);

        // C: if (gtk_toggle_button_get_active(radio_load))
        //        opt_set_int("int_opt_load_defs", 1);
        //     else if (gtk_toggle_button_get_active(radio_names))
        //        opt_set_int("int_opt_load_defs", 2);
        //     else
        //        opt_set_int("int_opt_load_defs", 0);
        if (_radioButtonTeamDefLoad.Active)
            OptionHelper.OptSetInt("int_opt_load_defs", 1);
        else if (_radioButtonTeamDefNames.Active)
            OptionHelper.OptSetInt("int_opt_load_defs", 2);
        else
            OptionHelper.OptSetInt("int_opt_load_defs", 0);

        // C: stat0 = STATUS_MAIN;
        Bygfoot.Stat0 = (int)Status0Value.StatusMain;

        // C: start_new_game();
        StartEnd.StartNewGame();

        // C: window_destroy(&window.startup);
        Gtk.Widget? startup = Variables.Window.Startup;
        Window.WindowDestroy(ref startup);
        Variables.Window.Startup = startup;

        // C: file_store_text_in_saves("last_country", country.sid);
        FileHelper.StoreTextInSaves("last_country", Variables.Country.SId);

        if (OptionHelper.OptInt("int_opt_calodds") == 0)
        {
            // C: for (i = 0; i < users->len; i++) user_set_up_team_new_game(&usr(i));
            foreach (User user in Variables.Users)
                User.SetUpTeamNewGame(user);

            // C: window_create(WINDOW_MAIN);
            Window.WindowCreate(WindowsType.Main);

            // TODO: game_gui_show_main (src/game_gui.c not yet converted).

            // C: if (statp != NULL) { debug_action(statp); g_free(statp); statp = NULL; }
            if (Variables.Statp is string action)
            {
                Debug.DebugAction(action);
                Variables.Statp = null;
            }
        }
        else
        {
            // C: free_users(TRUE);
            Free.FreeUsers(true);

            // C: debug_calibrate_betting_odds(opt_int(...), opt_int(...));
            Debug.DebugCalibrateBettingOdds(OptionHelper.OptInt("int_opt_calodds_skilldiffmax"),
                OptionHelper.OptInt("int_opt_calodds_matches"));

            // C: main_exit_program(EXIT_OK, NULL);
            Main.MainExitProgram(Bygfoot.ExitCode.Ok, null);
        }
    }

    /// <summary>
    /// The "Back to splash" button was clicked. Corresponds to the C handler
    /// on_button_team_selection_back_clicked of the "clicked" signal, which
    /// destroys the startup window and shows the splash window again.
    /// </summary>
    private void OnButtonTeamSelectionBackClicked(Button sender, EventArgs args)
    {
        // C: window_destroy(&window.startup);
        Gtk.Widget? startup = Variables.Window.Startup;
        Window.WindowDestroy(ref startup);
        Variables.Window.Startup = startup;

        // C: stat0 = STATUS_SPLASH;
        Bygfoot.Stat0 = (int)Status0Value.StatusSplash;

        // C: window_show_splash();
        Window.WindowShowSplash();
    }

    /// <summary>
    /// The "Quit" button was clicked. Corresponds to the C handler
    /// on_team_selection_cancel_clicked of the "clicked" signal, which
    /// exits the program.
    /// </summary>
    private void OnTeamSelectionCancelClicked(Button sender, EventArgs args)
    {
        // C: main_exit_program(EXIT_OK, NULL);
        Main.MainExitProgram(Bygfoot.ExitCode.Ok, null);
    }

    /// <summary>
    /// The selected country changed. Corresponds to the C handler
    /// on_combo_country_changed of the "changed" signal.
    /// </summary>
    private void OnComboCountryChanged(GObject.Object sender, GObject.Object.NotifySignalArgs args)
    {
        Debug.DebugPrintMessage("on_combo_country_changed\n");

        // C: GtkTreeIter iter; gtk_combo_box_get_active_iter(combobox, &iter);
        // GTK4: a GtkDropDown exposes its choice through the selected item.
        if (_comboCountry.SelectedItem is null)
            return;

        // C: if (!gtk_tree_model_iter_has_child(model, &iter))
        //        misc_callback_show_team_list(combobox, buf);   // buf = column 1 (country file)
        //     else
        //        gtk_widget_set_sensitive(button_add_player, FALSE);
        // Continent header rows are not selectable, so the selected row is a
        // country.
        if (_comboCountry.SelectedItem is ContinentItem)
        {
            // C: the capital rows are insensitive - the add-user button is off.
            _buttonAddPlayer.Sensitive = false;
            return;
        }

        // C: gtk_tree_model_get(gtk_combo_box_get_model(combobox), &iter, 1, &buf, -1);
        //     misc_callback_show_team_list(GTK_WIDGET(combobox), buf);
        //     — buf is column 1, the country name of the selected row.
        ShowTeamList(((CountryItem)_comboCountry.SelectedItem).Name);
    }

    /// <summary>
    /// Show the teams from the leagues in the given country: read the
    /// country file, fill the team and league lists, and enable the
    /// "Add player" button. Corresponds to the C function
    /// misc_callback_show_team_list (src/misc_callback_func.c), which is
    /// called when the selected country changed or at startup.
    /// </summary>
    /// <param name="countryName">Name of the selected country, eg 'brazil'.
    /// It is resolved to the country file 'country_&lt;name&gt;.xml' by
    /// CountryXml.XmlCountryRead.</param>
    public void ShowTeamList(string countryName)
    {
        Debug.DebugPrintMessage("misc_callback_show_team_list\n");

        // C: xml_country_read(country_file, NULL); — the NULL second
        // argument makes the C function use variables.country, and it then
        // resets the disable options.
        CountryXml.XmlCountryRead(countryName, Variables.Country);
        
        // C: treeview_show_team_list(treeview_startup, FALSE, FALSE).
        ShowTeamList();

        // C: treeview_show_leagues_combo().
        ShowLeaguesCombo();

        // C: gtk_widget_set_sensitive(lookup_widget(widget, "button_add_player"), TRUE).
        _buttonAddPlayer.Sensitive = true;
    }

    /// <summary>
    /// Fill the start league combo with the leagues of the selected country.
    /// Corresponds to the C function treeview_show_leagues_combo
    /// (src/treeview.c), whose model is treeview_create_league_list: the
    /// first row is the "Current league" entry, followed by the names of
    /// the country's leagues.
    /// </summary>
    private void ShowLeaguesCombo()
    {
        Gio.ListStore model = Gio.ListStore.New(GObject.Object.GetGType());

        // C: the first row is the gettext'd "Current league" entry; the
        // port has no gettext bindings, so the literal is used (see
        // Language.cs).
        model.Append(LeagueListItem.New("Current league"));

        foreach (League league in Variables.Country.Leagues)
            model.Append(LeagueListItem.New(league.Name));

        Gtk.SignalListItemFactory factory = Gtk.SignalListItemFactory.New();
        factory.OnSetup += OnSetupLeagueItem;
        factory.OnBind += OnBindLeagueItem;
        _comboBoxStartLeague.SetFactory(factory);
        _comboBoxStartLeague.SetModel(model);

        // C: gtk_combo_box_set_active(combo_leagues, 0).
        _comboBoxStartLeague.SetSelected(0);
    }

    /// <summary>
    /// Set up the widget of a league combo row. Corresponds to the text
    /// renderer of the C combo box (src/treeview.c), which shows the league
    /// name only.
    /// </summary>
    private static void OnSetupLeagueItem(Gtk.SignalListItemFactory factory, Gtk.SignalListItemFactory.SetupSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem)
            return;

        Gtk.Label label = Gtk.Label.New(string.Empty);
        listItem.SetChild(label);
    }

    /// <summary>
    /// Bind a league combo row to its label. Corresponds to the C combo
    /// box, which shows the name column of the model.
    /// </summary>
    private static void OnBindLeagueItem(Gtk.SignalListItemFactory factory, Gtk.SignalListItemFactory.BindSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem)
            return;

        if (listItem.GetItem() is not LeagueListItem leagueItem)
            return;

        if (listItem.GetChild() is Gtk.Label label)
            label.SetText(leagueItem.Name);
    }

    /// <summary>
    /// Fill the country dropdown with the country definition files.
    /// Corresponds to the combo box model setup of the C function
    /// window_show_startup (src/window.c): gtk_combo_box_set_model with
    /// the treeview_create_country_list model (src/treeview.c). The GTK3
    /// combo box showed a tree of continents with flag and name rows; the
    /// GtkDropDown replacement shows the same hierarchy with the continent
    /// as a heading row and the countries beneath it.
    /// </summary>
    /// <param name="countryFiles">The country file paths, already sorted by
    /// LanguagePickCountry with the language-preferred country first.</param>
    /// <param name="selectedCountry">Name of the country the dropdown selects,
    /// eg 'england' — it is the country whose teams the team list shows, so
    /// the displayed selection and the team list always agree.</param>
    public void PopulateComboCountry(List<string> countryFiles, string selectedCountry)
    {
        // C: model = treeview_create_country_list(country_files);
        //     gtk_combo_box_set_model(combo_country, model);
        // The C combo box showed a tree of continents with country rows
        // beneath them. The GtkDropDown replacement shows a flat list with
        // the continents as heading rows.
        HashSet<string> addedFiles = new(StringComparer.Ordinal);
        HashSet<string> addedContinents = new(StringComparer.Ordinal);

        // C: the rows are the path parts of <continent>/<country>/country_x.xml
        Gio.ListStore model = Gio.ListStore.New(GObject.Object.GetGType());

        // Group the country files by continent, preserving the sorted order.
        foreach (string countryFile in countryFiles)
        {
            // C: the rows are the path parts of
            // <continent>/<country>/country_x.xml; only the part before the
            // file is a country, and duplicate parts are skipped.
            string[] parts = countryFile.Split('/', '\\');
            if (parts.Length < 3)
                continue;

            if (!addedFiles.Add(countryFile))
                continue;

            string continentName = parts[^3];
            string countryName = parts[^2];

            if (addedContinents.Add(continentName))
                model.Append(ContinentItem.New(continentName));

            model.Append(CountryItem.New(countryName, countryFile, continentName));
        }

        // C: the renderers showed the flag pixbuf (column 0) and the name
        // (column 1) of the selected row.
        Gtk.SignalListItemFactory factory = Gtk.SignalListItemFactory.New();
        factory.OnSetup += OnSetupCountryItem;
        factory.OnBind += OnBindCountryItem;
        _comboCountry.SetFactory(factory);

        _comboCountry.SetModel(model);

        // The dropdown selects the entry of the country whose teams the team
        // list shows (C: gtk_combo_box_set_active(combo_country, country_index)
        // is commented out in the C code, which left the combo on the first
        // row and made the displayed country and the team list disagree).
        uint selected = uint.MaxValue;
        for (uint i = 0; i < model.GetNItems(); i++)
        {
            if (model.GetObject(i) is CountryItem country &&
                (string.Equals(country.Name, selectedCountry, StringComparison.Ordinal) ||
                 string.Equals(country.CountryFile, selectedCountry, StringComparison.Ordinal)))
            {
                selected = i;
                break;
            }
        }

        // Fall back to the first country row (the language-preferred country,
        // the default selection of the C combo box) if no entry matches.
        if (selected == uint.MaxValue)
        {
            for (uint i = 0; i < model.GetNItems(); i++)
            {
                if (model.GetObject(i) is CountryItem)
                {
                    selected = i;
                    break;
                }
            }
        }

        if (selected != uint.MaxValue)
            _comboCountry.SetSelected(selected);

        // C: the combo box's "changed" signal. GtkDropDown has no "changed"
        // signal, so the selection change is observed through its "selected"
        // property.
        Gtk.DropDown.SelectedPropertyDefinition.Notify(_comboCountry, OnComboCountryChanged, false);
    }

    /// <summary>
    /// Set up the widgets of a country row (a flag image and a name label).
    /// Corresponds to the cell renderer setup of the C combo box.
    /// </summary>
    private static void OnSetupCountryItem(Gtk.SignalListItemFactory factory, Gtk.SignalListItemFactory.SetupSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem)
            return;

        Gtk.Box box = Gtk.Box.New(Gtk.Orientation.Horizontal, 10);
        box.Append(Gtk.Image.New());
        box.Append(Gtk.Label.New(string.Empty));

        listItem.SetChild(box);
    }

    /// <summary>
    /// Bind a country row to its widgets (flag image and name label).
    /// Corresponds to the cell data function is_capital_sensitive of the C
    /// combo box, which showed the flag of country rows and made the
    /// capital rows insensitive. Continent rows are shown as heading rows
    /// and are not selectable.
    /// </summary>
    private static void OnBindCountryItem(Gtk.SignalListItemFactory factory, Gtk.SignalListItemFactory.BindSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem)
            return;

        if (listItem.GetItem() is not GObject.Object item)
            return;

        if (listItem.GetChild() is not Gtk.Box box)
            return;

        Gtk.Image? image = box.GetFirstChild() as Gtk.Image;
        Gtk.Label? label = image?.GetNextSibling() as Gtk.Label;

        if (item is ContinentItem continent)
        {
            // C: the capital rows — the continent heading.
            label?.SetText(continent.Name);
            label?.AddCssClass("heading");
            image?.SetVisible(false);

            // C: is_capital_sensitive — capital (continent) rows are not
            // sensitive, so they cannot be selected.
            listItem.Selectable = false;
        }
        else if (item is CountryItem country)
        {
            label?.SetText(country.Name);
            label?.RemoveCssClass("heading");

            // C: treeview_helper_insert_icon loads "flag_<name>.png" from
            // the support files if it exists; otherwise no image.
            if (FileHelper.FindSupportFile(country.FlagFile, false) is { } flagFile)
            {
                image?.SetFromFile(flagFile);
                image?.SetVisible(true);
            }
            else
                image?.SetVisible(false);

            listItem.Selectable = true;
        }
    }

    /// <summary>
    /// The player name entry was activated. Corresponds to the C handler
    /// on_entry_player_name_activate of the "activate" signal.
    /// </summary>
    private void OnEntryPlayerNameActivate(Entry sender, EventArgs args)
    {
        Debug.DebugPrintMessage("on_entry_player_name_activate\n");

        // C: on_button_add_player_clicked(NULL, NULL);
        OnButtonAddPlayerClicked(null, EventArgs.Empty);
    }

    /// <summary>
    /// Show the list of users. Corresponds to the C function
    /// treeview_show_users (src/treeview.c), which clears the treeview, sets
    /// up its columns and fills the model from the users array.
    /// </summary>
    private void ShowUsers()
    {
        // C: the rows are <index, name, team, league> (treeview_create_users).
        Gio.ListStore model = Gio.ListStore.New(GObject.Object.GetGType());

        for (int i = 0; i < Variables.Users.Count; i++)
        {
            User user = Variables.Users[i];

            // C: the league column showed the league the user's team belongs
            // to (league_cup_get_name_string of the team's clid).
            string leagueName = user.Team != null
                ? League.LeagueCupGetNameString(user.Team.Clid)
                : string.Empty;

            model.Append(UserListItem.New(user, leagueName, i + 1));
        }

        Gtk.SingleSelection selection = Gtk.SingleSelection.New(model);
        _treeViewUsers.SetModel(selection);
    }

    /// <summary>
    /// Show the list of teams. Corresponds to the C function
    /// treeview_show_team_list (src/treeview.c), called with show_cup_teams
    /// and show_user_teams both FALSE: only the non-user teams of the
    /// country's leagues are listed.
    /// </summary>
    private void ShowTeamList()
    {
        // C: the rows are <number, flag, team, league>.
        Gio.ListStore model = Gio.ListStore.New(GObject.Object.GetGType());

        int cnt = 1;
        foreach (League league in Variables.Country.Leagues)
        {
            foreach (Team team in league.Teams)
            {
                // C: teams of the user are not shown (team_is_user returns -1).
                if (Team.IsUser(team) == -1)
                    model.Append(TeamListItem.New(team, league.Name, cnt++));
            }
        }

        Gtk.SingleSelection selection = Gtk.SingleSelection.New(model);
        _treeViewStartup.SetModel(selection);
    }

    /// <summary>
    /// Set up the widgets of a user row (index, name, team and league
    /// columns). Corresponds to the columns of the C users treeview.
    /// </summary>
    private static void OnSetupUserItem(Gtk.SignalListItemFactory factory, Gtk.SignalListItemFactory.SetupSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem)
            return;

        Gtk.Box box = Gtk.Box.New(Gtk.Orientation.Horizontal, 10);
        for (int i = 0; i < 4; i++)
            box.Append(Gtk.Label.New(string.Empty));

        listItem.SetChild(box);
    }

    /// <summary>
    /// Bind a user row to its widgets (index, name, team and league).
    /// </summary>
    private static void OnBindUserItem(Gtk.SignalListItemFactory factory, Gtk.SignalListItemFactory.BindSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem)
            return;

        if (listItem.GetItem() is not UserListItem userItem)
            return;

        if (listItem.GetChild() is not Gtk.Box box)
            return;

        string[] texts =
        {
            userItem.Index.ToString(),
            userItem.User?.Name ?? string.Empty,
            userItem.User?.Team?.Name ?? string.Empty,
            userItem.LeagueName
        };

        int col = 0;
        Gtk.Widget? child = box.GetFirstChild();
        while (child != null && col < texts.Length)
        {
            if (child is Gtk.Label label)
                label.SetText(texts[col]);
            col++;
            child = child.GetNextSibling();
        }
    }

    /// <summary>
    /// A user row was activated. Corresponds to the C handler
    /// on_treeview_users_button_press_event, which removes the clicked user
    /// (misc_callback_remove_user, src/misc_callback_func.c).
    /// </summary>
    private void OnTreeViewUsersActivate(ListView sender, ListView.ActivateSignalArgs args)
    {
        // C: the users treeview removed the user of the clicked row.
        if (args.Position >= (uint)Variables.Users.Count)
            return;

        // C: user_remove(idx, FALSE);
        User.Remove((int)args.Position, false);

        // C: treeview_show_users(treeview_users) and
        //    treeview_show_team_list(treeview_startup, FALSE, FALSE).
        ShowUsers();
        ShowTeamList();

        if (Variables.Users.Count == 0)
        {
            // C: the "Start" button is off and the country combo is on again.
            _teamSelectionOk.Sensitive = false;
            _comboCountry.Sensitive = true;
        }
    }

    /// <summary>
    /// Set up the widgets of a team row (index, team and league columns).
    /// Corresponds to the columns of the C team list treeview.
    /// </summary>
    private static void OnSetupTeamItem(Gtk.SignalListItemFactory factory, Gtk.SignalListItemFactory.SetupSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem)
            return;

        Gtk.Box box = Gtk.Box.New(Gtk.Orientation.Horizontal, 10);
        for (int i = 0; i < 3; i++)
            box.Append(Gtk.Label.New(string.Empty));

        listItem.SetChild(box);
    }

    /// <summary>
    /// Bind a team row to its widgets (index, team and league).
    /// </summary>
    private static void OnBindTeamItem(Gtk.SignalListItemFactory factory, Gtk.SignalListItemFactory.BindSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem)
            return;

        if (listItem.GetItem() is not TeamListItem teamItem)
            return;

        if (listItem.GetChild() is not Gtk.Box box)
            return;

        string[] texts =
        {
            teamItem.Index.ToString(),
            teamItem.Team?.Name ?? string.Empty,
            teamItem.LeagueName
        };

        int col = 0;
        Gtk.Widget? child = box.GetFirstChild();
        while (child != null && col < texts.Length)
        {
            if (child is Gtk.Label label)
                label.SetText(texts[col]);
            col++;
            child = child.GetNextSibling();
        }
    }
}

/// <summary>
/// A team entry of the startup window's team list. The C tree view showed
/// the teams of the country's leagues as flag, name and league columns;
/// the GtkListView replacement shows the same row.
/// </summary>
[GObject.Subclass<GObject.Object>]
public partial class TeamListItem
{
    /// <summary>The team this entry represents.</summary>
    public Team Team { get; set; }

    /// <summary>The name of the league the team belongs to.</summary>
    public string LeagueName { get; set; } = string.Empty;

    /// <summary>The number of the entry (1-based), shown as the index column.</summary>
    public int Index { get; set; }

    /// <summary>
    /// Create a team entry. GObject instances are created through
    /// NewWithProperties, so this factory supplies the entry values.
    /// </summary>
    public static TeamListItem New(Team team, string leagueName, int index)
    {
        TeamListItem item = TeamListItem.NewWithProperties([]);
        item.Team = team;
        item.LeagueName = leagueName;
        item.Index = index;
        return item;
    }
}

/// <summary>
/// A league entry of the startup window's start league combo. The C combo
/// box showed the "Current league" entry and the names of the country's
/// leagues; the GtkDropDown replacement shows the same rows.
/// </summary>
[GObject.Subclass<GObject.Object>]
public partial class LeagueListItem
{
    /// <summary>The name displayed for the entry.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Create a league entry. GObject instances are created through
    /// NewWithProperties, so this factory supplies the entry values.
    /// </summary>
    public static LeagueListItem New(string name)
    {
        LeagueListItem item = LeagueListItem.NewWithProperties([]);
        item.Name = name;
        return item;
    }
}

/// <summary>
/// A user entry of the startup window's user list. The C tree view showed
/// the added users as name, team and league columns; the GtkListView
/// replacement shows the same row.
/// </summary>
[GObject.Subclass<GObject.Object>]
public partial class UserListItem
{
    /// <summary>The user this entry represents.</summary>
    public User User { get; set; }

    /// <summary>The name of the league this entry belongs to.</summary>
    public string LeagueName { get; set; } = string.Empty;

    /// <summary>The number of the entry (1-based), shown as the index column.</summary>
    public int Index { get; set; }

    /// <summary>
    /// Create a user entry. GObject instances are created through
    /// NewWithProperties, so this factory supplies the entry values.
    /// </summary>
    public static UserListItem New(User user, string leagueName, int index)
    {
        UserListItem item = UserListItem.NewWithProperties([]);
        item.User = user;
        item.LeagueName = leagueName;
        item.Index = index;
        return item;
    }
}
