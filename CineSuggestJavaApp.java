package com.cinesuggest;

import com.google.gson.*;

import javax.swing.*;
import javax.swing.table.DefaultTableModel;
import java.awt.*;
import java.net.*;
import java.net.http.*;
import java.nio.charset.StandardCharsets;
import java.util.List;

public class CineSuggestJavaApp extends JFrame {

    private final CookieManager cookies =
            new CookieManager(null, CookiePolicy.ACCEPT_ALL);

    private final HttpClient http = HttpClient.newBuilder()
            .cookieHandler(cookies)
            .connectTimeout(java.time.Duration.ofSeconds(10))
            .build();

    private final Gson gson = new Gson();

    private String baseUrl = "https://localhost:7180";

    private final JTextField searchField = new JTextField(16);

    private final JComboBox<String> genreBox =
            new JComboBox<>(new String[]{"All genres"});

    private final JComboBox<String> sortBox =
            new JComboBox<>(new String[]{"rating", "title", "year"});

    private final JLabel status = new JLabel("Not connected");

    private final DefaultTableModel movieModel =
            new DefaultTableModel(
                    new Object[]{"ID", "Title", "Genres", "Language",
                            "Year", "Rating", "Votes"}, 0) {
                public boolean isCellEditable(int r, int c) {
                    return false;
                }
            };

    private final JTable movieTable = new JTable(movieModel);

    private final DefaultTableModel recModel =
            new DefaultTableModel(
                    new Object[]{"Match", "Title", "Genres",
                            "Language", "Year", "Reason"}, 0) {
                public boolean isCellEditable(int r, int c) {
                    return false;
                }
            };

    private final JTable recTable = new JTable(recModel);

    private final DefaultTableModel watchModel =
            new DefaultTableModel(
                    new Object[]{"ID", "Title", "Genres",
                            "Language", "Year", "Rating"}, 0) {
                public boolean isCellEditable(int r, int c) {
                    return false;
                }
            };

    private final JTable watchTable = new JTable(watchModel);


    public CineSuggestJavaApp() {

        super("CineSuggest - Java REST API Client");

        setDefaultCloseOperation(EXIT_ON_CLOSE);
        setSize(1050, 680);
        setLocationRelativeTo(null);

        setLayout(new BorderLayout(8, 8));

        add(buildHeader(), BorderLayout.NORTH);

        JTabbedPane tabs = new JTabbedPane();

        tabs.addTab("Browse Movies", buildBrowse());
        tabs.addTab("Recommendations", buildRecommendations());
        tabs.addTab("My Watchlist", buildWatchlist());

        add(tabs, BorderLayout.CENTER);

        JPanel footer = new JPanel(new BorderLayout());

        footer.setBorder(
                BorderFactory.createEmptyBorder(5, 10, 8, 10)
        );

        footer.add(status, BorderLayout.WEST);

        JButton login = new JButton("Login");
        login.addActionListener(e -> login());

        JButton logout = new JButton("Logout");
        logout.addActionListener(e -> logout());

        JPanel actions = new JPanel();

        actions.add(login);
        actions.add(logout);

        footer.add(actions, BorderLayout.EAST);

        add(footer, BorderLayout.SOUTH);

        refreshGenres();
        loadMovies();
    }


    private JPanel buildHeader() {

        JPanel p = new JPanel(new FlowLayout(FlowLayout.LEFT));

        p.add(new JLabel("API server:"));

        JTextField url = new JTextField(baseUrl, 22);

        JButton set = new JButton("Connect");

        set.addActionListener(e -> {

            baseUrl = url.getText().trim().replaceAll("/+$", "");

            refreshGenres();
            loadMovies();
        });

        p.add(url);
        p.add(set);

        return p;
    }


    private JPanel buildBrowse() {

        JPanel p = new JPanel(new BorderLayout(6, 6));

        JPanel filters = new JPanel(
                new FlowLayout(FlowLayout.LEFT)
        );

        filters.add(new JLabel("Search:"));
        filters.add(searchField);

        filters.add(new JLabel("Genre:"));
        filters.add(genreBox);

        filters.add(new JLabel("Sort:"));
        filters.add(sortBox);

        JButton go = new JButton("Search");
        go.addActionListener(e -> loadMovies());

        filters.add(go);

        JButton clear = new JButton("Clear");

        clear.addActionListener(e -> {

            searchField.setText("");
            genreBox.setSelectedIndex(0);

            loadMovies();
        });

        filters.add(clear);

        p.add(filters, BorderLayout.NORTH);

        p.add(new JScrollPane(movieTable), BorderLayout.CENTER);

        JPanel buttons = new JPanel();

        JButton details = new JButton("Movie Details");
        details.addActionListener(e -> showDetails(movieTable));

        JButton rate = new JButton("Rate (1-5)");
        rate.addActionListener(e -> rateMovie());

        JButton watch = new JButton("Add / Remove Watchlist");
        watch.addActionListener(e -> toggleWatchlist());

        buttons.add(details);
        buttons.add(rate);
        buttons.add(watch);

        p.add(buttons, BorderLayout.SOUTH);

        return p;
    }


    private JPanel buildRecommendations() {

        JPanel p = new JPanel(new BorderLayout(6, 6));

        p.add(
                new JLabel(
                        "Sign in to view recommendations based on your saved preferences.",
                        SwingConstants.CENTER
                ),
                BorderLayout.NORTH
        );

        p.add(new JScrollPane(recTable), BorderLayout.CENTER);

        JButton refresh = new JButton("Load Recommendations");

        refresh.addActionListener(e -> loadRecommendations());

        p.add(refresh, BorderLayout.SOUTH);

        return p;
    }


    private JPanel buildWatchlist() {

        JPanel p = new JPanel(new BorderLayout(6, 6));

        p.add(new JScrollPane(watchTable), BorderLayout.CENTER);

        JButton refresh = new JButton("Refresh Watchlist");
        refresh.addActionListener(e -> loadWatchlist());

        JButton details = new JButton("Movie Details");
        details.addActionListener(e -> showDetails(watchTable));

        JPanel b = new JPanel();

        b.add(refresh);
        b.add(details);

        p.add(b, BorderLayout.SOUTH);

        return p;
    }


    // CORRECTED API REQUEST METHOD

    private JsonElement request(
            String method,
            String path,
            JsonElement body
    ) {

        try {

            URI uri = URI.create(baseUrl + path);

            HttpRequest.Builder b = HttpRequest.newBuilder(uri)
                    .timeout(java.time.Duration.ofSeconds(20))
                    .header("Accept", "application/json");

            if (body != null) {

                b.header("Content-Type", "application/json")
                        .method(
                                method,
                                HttpRequest.BodyPublishers.ofString(
                                        gson.toJson(body)
                                )
                        );

            } else {

                b.method(
                        method,
                        HttpRequest.BodyPublishers.noBody()
                );
            }

            HttpResponse<String> response = http.send(
                    b.build(),
                    HttpResponse.BodyHandlers.ofString(
                            StandardCharsets.UTF_8
                    )
            );

            if (response.statusCode() < 200 ||
                    response.statusCode() >= 300) {

                throw new RuntimeException(
                        "HTTP " + response.statusCode()
                                + ": " + response.body()
                );
            }

            String responseText = response.body().trim();

            return responseText.isEmpty()
                    ? JsonNull.INSTANCE
                    : JsonParser.parseString(responseText);

        } catch (InterruptedException ex) {

            Thread.currentThread().interrupt();

            throw new RuntimeException(
                    "API request interrupted.", ex
            );

        } catch (Exception ex) {

            throw new RuntimeException(
                    "API request failed: " + ex.getMessage(), ex
            );
        }
    }


    private void runAsync(String label, Runnable task) {

        status.setText(label + "...");

        new SwingWorker<Void, Void>() {

            String error;

            protected Void doInBackground() {

                try {

                    task.run();

                } catch (Exception ex) {

                    error = ex.getMessage();
                }

                return null;
            }

            protected void done() {

                if (error == null) {

                    status.setText(label + " completed");

                } else {

                    status.setText("Request failed");

                    showError(error);
                }
            }

        }.execute();
    }


    private void refreshGenres() {

        runAsync("Loading genres", () -> {

            JsonArray a = request(
                    "GET",
                    "/api/genres",
                    null
            ).getAsJsonArray();

            SwingUtilities.invokeLater(() -> {

                genreBox.removeAllItems();

                genreBox.addItem("All genres");

                for (JsonElement x : a) {

                    genreBox.addItem(x.getAsString());
                }
            });
        });
    }


    private void loadMovies() {

        runAsync("Loading movies", () -> {

            try {

                String q = URLEncoder.encode(
                        searchField.getText().trim(),
                        StandardCharsets.UTF_8
                );

                String g = genreBox.getSelectedIndex() <= 0
                        ? ""
                        : URLEncoder.encode(
                        String.valueOf(
                                genreBox.getSelectedItem()
                        ),
                        StandardCharsets.UTF_8
                );

                String sort = URLEncoder.encode(
                        String.valueOf(sortBox.getSelectedItem()),
                        StandardCharsets.UTF_8
                );

                JsonArray a = request(
                        "GET",
                        "/api/movies?q=" + q
                                + "&genre=" + g
                                + "&sort=" + sort,
                        null
                ).getAsJsonArray();

                SwingUtilities.invokeLater(() -> {

                    movieModel.setRowCount(0);

                    for (JsonElement e : a) {

                        addMovieRow(
                                movieModel,
                                e.getAsJsonObject(),
                                false
                        );
                    }
                });

            } catch (Exception ex) {

                throw new RuntimeException(ex);
            }
        });
    }


    private void loadRecommendations() {

        runAsync("Loading recommendations", () -> {

            JsonArray a = request(
                    "GET",
                    "/api/recommendations",
                    null
            ).getAsJsonArray();

            SwingUtilities.invokeLater(() -> {

                recModel.setRowCount(0);

                for (JsonElement e : a) {

                    JsonObject o = e.getAsJsonObject();

                    JsonObject m = o.getAsJsonObject("movie");

                    recModel.addRow(new Object[]{

                            o.has("match")
                                    ? o.get("match").getAsString() + "%"
                                    : "",

                            str(m, "title"),
                            str(m, "genres"),
                            str(m, "language"),
                            str(m, "releaseYear"),

                            o.has("reasons")
                                    ? o.get("reasons").toString()
                                    : ""
                    });
                }
            });
        });
    }


    private void loadWatchlist() {

        runAsync("Loading watchlist", () -> {

            JsonArray a = request(
                    "GET",
                    "/api/watchlist",
                    null
            ).getAsJsonArray();

            SwingUtilities.invokeLater(() -> {

                watchModel.setRowCount(0);

                for (JsonElement e : a) {

                    addMovieRow(
                            watchModel,
                            e.getAsJsonObject(),
                            false
                    );
                }
            });
        });
    }


    private void addMovieRow(
            DefaultTableModel model,
            JsonObject m,
            boolean ignored
    ) {

        String genres = m.has("genres")
                ? m.get("genres").toString()
                .replace("[", "")
                .replace("]", "")
                .replace("\"", "")
                : "";

        model.addRow(new Object[]{

                str(m, "movieId"),
                str(m, "title"),
                genres,
                str(m, "language"),
                str(m, "releaseYear"),
                str(m, "averageRating"),
                str(m, "ratingCount")
        });
    }


    private String str(JsonObject o, String key) {

        return o.has(key) && !o.get(key).isJsonNull()
                ? o.get(key).getAsString()
                : "";
    }


    private Integer selectedId(JTable t) {

        int r = t.getSelectedRow();

        if (r < 0) {

            JOptionPane.showMessageDialog(
                    this,
                    "Select a movie first."
            );

            return null;
        }

        return Integer.parseInt(
                t.getValueAt(r, 0).toString()
        );
    }


    private void showDetails(JTable t) {

        Integer id = selectedId(t);

        if (id == null) return;

        runAsync("Loading details", () -> {

            JsonObject m = request(
                    "GET",
                    "/api/movies/" + id,
                    null
            ).getAsJsonObject();

            String msg = "Title: " + str(m, "title")
                    + "\nGenres: " + m.get("genres")
                    + "\nLanguage: " + str(m, "language")
                    + "\nYear: " + str(m, "releaseYear")
                    + "\nRating: " + str(m, "averageRating")
                    + " (" + str(m, "ratingCount") + " votes)"
                    + "\n\n" + str(m, "description");

            SwingUtilities.invokeLater(() -> {

                JOptionPane.showMessageDialog(
                        this,
                        msg,
                        "Movie Details",
                        JOptionPane.INFORMATION_MESSAGE
                );
            });
        });
    }


    private void login() {

        JTextField email = new JTextField(
                "user@cinesuggest.com"
        );

        JPasswordField pass = new JPasswordField();

        JPanel p = new JPanel(new GridLayout(0, 1));

        p.add(new JLabel("Email"));
        p.add(email);

        p.add(new JLabel("Password"));
        p.add(pass);

        if (JOptionPane.showConfirmDialog(
                this,
                p,
                "CineSuggest Login",
                JOptionPane.OK_CANCEL_OPTION
        ) != JOptionPane.OK_OPTION) {

            return;
        }

        JsonObject body = new JsonObject();

        body.addProperty(
                "email",
                email.getText().trim()
        );

        body.addProperty(
                "password",
                new String(pass.getPassword())
        );

        runAsync("Signing in", () -> {

            JsonElement e = request(
                    "POST",
                    "/api/auth/login",
                    body
            );

            SwingUtilities.invokeLater(() -> {

                JOptionPane.showMessageDialog(
                        this,
                        e.toString(),
                        "Login",
                        JOptionPane.INFORMATION_MESSAGE
                );
            });
        });
    }


    private void logout() {

        runAsync("Signing out", () -> {

            request(
                    "POST",
                    "/api/auth/logout",
                    new JsonObject()
            );
        });
    }


    private void rateMovie() {

        Integer id = selectedId(movieTable);

        if (id == null) return;

        String v = JOptionPane.showInputDialog(
                this,
                "Enter rating from 1 to 5:"
        );

        if (v == null) return;

        try {

            int rating = Integer.parseInt(v);

            if (rating < 1 || rating > 5) {

                throw new NumberFormatException();
            }

            JsonObject body = new JsonObject();

            body.addProperty("rating", rating);

            runAsync("Submitting rating", () -> {

                JsonElement r = request(
                        "POST",
                        "/api/movies/" + id + "/rate",
                        body
                );

                SwingUtilities.invokeLater(() -> {

                    JOptionPane.showMessageDialog(
                            this,
                            r.toString(),
                            "Rating saved",
                            JOptionPane.INFORMATION_MESSAGE
                    );
                });

                loadMovies();
            });

        } catch (NumberFormatException ex) {

            showError(
                    "Rating must be a whole number from 1 to 5."
            );
        }
    }


    private void toggleWatchlist() {

        Integer id = selectedId(movieTable);

        if (id == null) return;

        runAsync("Updating watchlist", () -> {

            JsonElement r = request(
                    "POST",
                    "/api/watchlist/" + id,
                    new JsonObject()
            );

            SwingUtilities.invokeLater(() -> {

                JOptionPane.showMessageDialog(
                        this,
                        r.toString(),
                        "Watchlist",
                        JOptionPane.INFORMATION_MESSAGE
                );
            });

            loadWatchlist();
        });
    }


    private void showError(String message) {

        JOptionPane.showMessageDialog(
                this,
                message == null ? "Unknown error" : message,
                "CineSuggest API",
                JOptionPane.ERROR_MESSAGE
        );
    }


    public static void main(String[] args) {

        SwingUtilities.invokeLater(() -> {

            new CineSuggestJavaApp().setVisible(true);

        });
    }
}
