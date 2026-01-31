<?php
$data =file_get_contents("https://run.mocky.io/v3/02239ba9-cd16-444c-b427-4fb81a4988ff");
$datos = json_decode($data);
for ($i = 0; $i < count($datos); $i++){
?>
<table border"4">
        <tr>
            <td>id</td>
            <td>
                <?php echo $datos[$i]->{'id'}; ?>
            </td>
        </tr>
        <tr>
            <td>nombre</td>
            <td>
                <?php echo $datos[$i]->{'name'};?>
            </td>
        </tr>
        <tr>
            <td>Lazamiento</td>
            <td>
                <?php echo $datos[$i]->{'air_date'};?>
            </td>
        </tr>
        <tr>
            <td>episodio</td>
            <td>
                <?php echo $datos[$i]->{'episode'};?>
            </td>
        </tr>
        <tr>
            <td>caracteres</td>
            <td>
                <?php echo $datos[$i]->{'characters'};?>
            </td>
        </tr>
        <tr>
            <td>url</td>
            <td>
                <?php echo $datos[$i]->{'url'};?>
            </td>
        </tr>
        <tr>
            <td>Creacion</td>
            <td>
                <?php echo $datos[$i]->{'created'};?>
            </td>
        </tr>
    </table><br>
</body>
<?php
}
?>

