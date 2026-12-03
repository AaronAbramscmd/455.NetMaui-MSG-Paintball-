
<?php

header("Content-Type: application/json");
header("Access-Control-Allow-Origin: *");
header("Access-Control-Allow-Methods: GET, OPTIONS");

if ($_SERVER["REQUEST_METHOD"] == "OPTIONS") {
    http_response_code(200);
    exit();
}

if ($_SERVER["REQUEST_METHOD"] != "GET") {
    http_response_code(405);

    echo json_encode([
        "success" => false,
        "message" => "GET requests only."
    ]);

    exit();
}

$prices = [

    [
        "category" => "Walk-On",
        "name" => "Admission and Air Fills",
        "description" => "General admission with air fills.",
        "price" => "$20.00"
    ],

    [
        "category" => "Walk-On",
        "name" => "Admission, Air Fills and Rental Equipment",
        "description" => "Includes Tippmann 98, air tank, barrel sock and paintball mask.",
        "price" => "$35.00"
    ],

    [
        "category" => "Rentals",
        "name" => "Thermal Upgrade Mask",
        "description" => "Thermal upgrade mask rental.",
        "price" => "$5.00"
    ],

    [
        "category" => "Rentals",
        "name" => "Camo Coverall",
        "description" => "Camo coverall rental.",
        "price" => "$10.00"
    ],

    [
        "category" => "Rentals",
        "name" => "Compressed Air Tank",
        "description" => "Limited quantities available.",
        "price" => "$10.00"
    ],

    [
        "category" => "Equipment",
        "name" => "Tippmann A-5 with Response Trigger",
        "description" => "Additional charge on top of rental fee.",
        "price" => "$20.00"
    ],

    [
        "category" => "Equipment",
        "name" => "Planet Eclipse EMEK with PAL Hopper",
        "description" => "Additional charge on top of rental fee.",
        "price" => "$20.00"
    ],

    [
        "category" => "Paintballs",
        "name" => ".68 Caliber - 500 Paintballs",
        "description" => "Field paint only.",
        "price" => "$20.00"
    ],

    [
        "category" => "Paintballs",
        "name" => ".68 Caliber - 1,000 Paintballs",
        "description" => "Field paint only.",
        "price" => "$35.00"
    ],

    [
        "category" => "Paintballs",
        "name" => ".68 Caliber - 2,000 Paintballs",
        "description" => "Field paint only.",
        "price" => "$70.00"
    ],

    [
        "category" => "Paintballs",
        "name" => ".50 Caliber - 500 Paintballs",
        "description" => "Field paint only.",
        "price" => "$20.00"
    ],

    [
        "category" => "Paintballs",
        "name" => ".50 Caliber - 2,000 Paintballs",
        "description" => "Field paint only.",
        "price" => "$70.00"
    ],

    [
        "category" => "Packages",
        "name" => "Package #1",
        "description" => "Admission, air fills, rental equipment and 500 paintballs.",
        "price" => "$50.00"
    ],

    [
        "category" => "Packages",
        "name" => "Package #2",
        "description" => "Admission, air fills, rental equipment and 1,000 paintballs.",
        "price" => "$60.00"
    ],

    [
        "category" => "Equipment for Purchase",
        "name" => "Basic Gloves",
        "description" => "Basic paintball gloves.",
        "price" => "$5.00"
    ],

    [
        "category" => "Equipment for Purchase",
        "name" => "Half-Finger Hard Shell Gloves",
        "description" => "Half-finger hard shell gloves.",
        "price" => "$15.00"
    ],

    [
        "category" => "Equipment for Purchase",
        "name" => "Full-Finger Hard Shell Gloves",
        "description" => "Full-finger hard shell gloves.",
        "price" => "$20.00"
    ],

    [
        "category" => "Equipment for Purchase",
        "name" => "Neck Protector",
        "description" => "Paintball neck protection.",
        "price" => "$6.00"
    ],

    [
        "category" => "Equipment for Purchase",
        "name" => "Barrel Sock",
        "description" => "Price varies by item.",
        "price" => "$5.00 - $15.00"
    ],

    [
        "category" => "Equipment for Purchase",
        "name" => "Pod Pack with Pods",
        "description" => "Paintball pod pack with pods.",
        "price" => "$25.00"
    ],

    [
        "category" => "Equipment for Purchase",
        "name" => "Chest Protector",
        "description" => "Paintball chest protection.",
        "price" => "$30.00"
    ],

    [
        "category" => "Equipment for Purchase",
        "name" => "Paintball Pod",
        "description" => "Individual pod.",
        "price" => "$4.00 each"
    ],

    [
        "category" => "Other",
        "name" => "Enola Gaye Pull Pin Paint Grenade",
        "description" => "Price per grenade.",
        "price" => "$15.00"
    ],

    [
        "category" => "Other",
        "name" => "Smoke Grenade",
        "description" => "Price per grenade.",
        "price" => "$12.00"
    ]

];

echo json_encode([
    "success" => true,
    "tax_included" => false,
    "message" => "Prices are subject to change without notice. Field paint only.",
    "prices" => $prices
]);

?>
