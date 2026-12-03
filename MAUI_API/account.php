
<?php

header("Content-Type: application/json");
header("Access-Control-Allow-Origin: *");
header("Access-Control-Allow-Methods: GET, POST, OPTIONS");
header("Access-Control-Allow-Headers: Content-Type");

if ($_SERVER["REQUEST_METHOD"] == "OPTIONS") {
    http_response_code(200);
    exit();
}

require_once "../db.php";

try {

    // GET: Load player information and reservations

    if ($_SERVER["REQUEST_METHOD"] == "GET") {

        $player_id = filter_input(INPUT_GET, "player_id", FILTER_VALIDATE_INT);

        if (!$player_id) {
            http_response_code(400);

            echo json_encode([
                "success" => false,
                "message" => "Invalid player ID."
            ]);

            exit();
        }

        $playerQuery = $pdo->prepare(
            "SELECT Player_ID, First_Name, Last_Name, Player_Email
             FROM player
             WHERE Player_ID = ?"
        );

        $playerQuery->execute([$player_id]);

        $player = $playerQuery->fetch(PDO::FETCH_ASSOC);

        if (!$player) {
            http_response_code(404);

            echo json_encode([
                "success" => false,
                "message" => "Player account not found."
            ]);

            exit();
        }

        $gameQuery = $pdo->prepare(
            "SELECT Game_ID, Game_Type, Date, Time, Location
             FROM game
             WHERE Player_ID = ?
             ORDER BY Date, Time"
        );

        $gameQuery->execute([$player_id]);

        $games = $gameQuery->fetchAll(PDO::FETCH_ASSOC);

        echo json_encode([
            "success" => true,
            "player" => $player,
            "games" => $games
        ]);

        exit();
    }

    // POST: Cancel a reservation

    if ($_SERVER["REQUEST_METHOD"] == "POST") {

        $data = json_decode(file_get_contents("php://input"), true);

        $player_id = filter_var(
            $data["player_id"] ?? null,
            FILTER_VALIDATE_INT
        );

        $game_id = filter_var(
            $data["game_id"] ?? null,
            FILTER_VALIDATE_INT
        );

        if (!$player_id || !$game_id) {
            http_response_code(400);

            echo json_encode([
                "success" => false,
                "message" => "Player ID or game ID is invalid."
            ]);

            exit();
        }

        $deleteQuery = $pdo->prepare(
            "DELETE FROM game
             WHERE Game_ID = ? AND Player_ID = ?"
        );

        $deleteQuery->execute([$game_id, $player_id]);

        if ($deleteQuery->rowCount() > 0) {

            echo json_encode([
                "success" => true,
                "message" => "Your reservation has been canceled."
            ]);

        } else {

            echo json_encode([
                "success" => false,
                "message" => "Reservation not found or already canceled."
            ]);

        }

        exit();
    }

    http_response_code(405);

    echo json_encode([
        "success" => false,
        "message" => "Method not allowed."
    ]);

} catch (PDOException $e) {

    http_response_code(500);

    echo json_encode([
        "success" => false,
        "message" => "Database error."
    ]);

}

?>
