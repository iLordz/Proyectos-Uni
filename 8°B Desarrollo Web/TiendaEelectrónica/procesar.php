<?php
$secretKey = "6LecYF8pAAAAAGnOfDg919l8EW5h2pjbixaSb-tJ";
$response = $_POST['g-recaptcha-response'];

$verify = file_get_contents("https://www.google.com/recaptcha/api/siteverify?secret={$secretKey}&response={$response}");
$data = json_decode($verify);

if ($data->success) {
} else {
    echo "Error en reCAPTCHA";
}
?>
