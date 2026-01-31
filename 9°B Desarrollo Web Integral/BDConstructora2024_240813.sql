-- MariaDB dump 10.19  Distrib 10.4.25-MariaDB, for Win64 (AMD64)
--
-- Host: 127.0.0.1    Database: bdconstructora2024
-- ------------------------------------------------------
-- Server version	10.4.25-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `categoriamaterial`
--

DROP TABLE IF EXISTS `categoriamaterial`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `categoriamaterial` (
  `idcategoria` int(11) NOT NULL AUTO_INCREMENT,
  `NomCategoria` varchar(145) NOT NULL,
  `extra` varchar(145) DEFAULT NULL,
  PRIMARY KEY (`idcategoria`)
) ENGINE=InnoDB AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categoriamaterial`
--

LOCK TABLES `categoriamaterial` WRITE;
/*!40000 ALTER TABLE `categoriamaterial` DISABLE KEYS */;
INSERT INTO `categoriamaterial` VALUES (7,'Polvos','P'),(8,'Metales','a'),(9,'Blocks','b'),(10,'Ladrillos y prod Barro','L'),(13,'Maderas',''),(14,'Estucos y repellados',NULL),(17,'Plomeria',''),(18,'Prefabricado',NULL);
/*!40000 ALTER TABLE `categoriamaterial` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `material`
--

DROP TABLE IF EXISTS `material`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `material` (
  `Idmaterial` int(11) NOT NULL AUTO_INCREMENT,
  `NombreMat` varchar(145) NOT NULL,
  `Marca` varchar(145) NOT NULL,
  `Categoria` int(11) NOT NULL,
  `UnidadMedida` varchar(100) NOT NULL,
  PRIMARY KEY (`Idmaterial`),
  KEY `materialcategoria` (`Categoria`),
  CONSTRAINT `materialcategoria` FOREIGN KEY (`Categoria`) REFERENCES `categoriamaterial` (`idcategoria`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=28 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `material`
--

LOCK TABLES `material` WRITE;
/*!40000 ALTER TABLE `material` DISABLE KEYS */;
INSERT INTO `material` VALUES (2,'Cal','Calhídra',7,'Bulto 25 kg'),(3,'Cemento','Cruz Azul',7,'Bulto 50 kg'),(4,'Varilla 3/8','Zintra',8,'Pieza de 12 mts'),(5,'Armex 1/4','Zintra',8,'Pieza de 6 mts'),(6,'Ladrillo rojo','--',10,'Pieza 20x10x4 cm'),(7,'Block ligero blanco','--',9,'pieza'),(8,'Block Macizo gris','--',9,'pieza'),(12,'UNIBLOCK ULTRA AP','UNIBLOCK',7,'bulto 40 kg'),(13,'BLOCK HUECO (8 PULGADAS)  2 HOYOS','--',9,'Pieza'),(14,'Polin de 3 pulgadas de ancho','--',13,'Pieza'),(16,'VIDRIO BLOCK DECO ROMBOS 19 X 19 X 8 CM','Index internacional',9,'pieza'),(18,'Varilla Corrugada 5/8','--',8,'pieza de 12 metros'),(19,'Alambrón','--',8,'Metro lineal'),(21,'alambre recocido','hylsa',8,'Kilogramo'),(22,'Llave','Rotoplas',17,'pieza'),(23,'manguera sanitaria','Foset',17,'Pieza 52 cm'),(24,'Tuerca','90',13,'90'),(25,'55','55',10,'55'),(27,'55','55',7,'55');
/*!40000 ALTER TABLE `material` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `obra`
--

DROP TABLE IF EXISTS `obra`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `obra` (
  `idObra` int(11) NOT NULL AUTO_INCREMENT,
  `NombreObra` varchar(150) NOT NULL,
  `Direccion` varchar(250) NOT NULL,
  `FechaInicio` datetime DEFAULT NULL,
  `FechaFinal` datetime DEFAULT NULL,
  `Dueño` varchar(200) DEFAULT NULL,
  `Responsable` varchar(200) DEFAULT NULL,
  `Tel_Resp` varchar(20) DEFAULT NULL,
  `Correo_Resp` varchar(250) DEFAULT NULL,
  PRIMARY KEY (`idObra`)
) ENGINE=InnoDB AUTO_INCREMENT=21 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `obra`
--

LOCK TABLES `obra` WRITE;
/*!40000 ALTER TABLE `obra` DISABLE KEYS */;
INSERT INTO `obra` VALUES (1,'Locales Comerciales ','Cuautlancingo','2024-01-05 00:00:00','2024-05-12 00:00:00','Rafael Ortega','Victor Juarez','123','123'),(2,'Residencia Cotzomi','San Luis Teolocholco','2023-10-02 00:00:00','2024-05-27 00:00:00','Edilberto Cotzomi','Mario Alberto','54321','54321'),(3,'Cisterna 8000 Litros','Cuauhtemoc 58 La paz','2023-11-13 00:00:00','2024-04-02 00:00:00','Paola Ortega Quiroz','Arq. Juan de Dios Mendez','9879','uno@gmail.com'),(6,'Estacionamiento','Balcones del sur','2024-03-04 00:00:00','2024-05-30 00:00:00','David Aguirre','Arq. Juan Carlos Huerta','789','David@gmail.com'),(8,'Bodega de abarrotes','Las fuentes','2023-02-06 00:00:00','2024-04-30 00:00:00','Raúl Melo','Arq. Juan Carlos Huerta','79','Raul@gmail.com'),(12,'Barda perimetral','Cholula','2023-12-12 00:00:00','2024-12-12 00:00:00','Juan Perez','ALberto Ramirez','12','12@gmail.com'),(15,'piscina','piscina','2024-04-01 00:00:00','2024-05-09 00:00:00','yo','yo','63543543','uno@gmail.com'),(17,'Colado','44','2024-04-08 00:00:00','2024-04-08 00:00:00','44','44','44','44'),(20,'100','100','0000-00-00 00:00:00','0000-00-00 00:00:00','100','100','100','100');
/*!40000 ALTER TABLE `obra` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `obramaterialproveedor`
--

DROP TABLE IF EXISTS `obramaterialproveedor`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `obramaterialproveedor` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `Recibio` varchar(150) NOT NULL,
  `Entrega` varchar(150) NOT NULL,
  `Cantidad` int(11) NOT NULL,
  `Fecha_entrega` date NOT NULL,
  `material` int(11) NOT NULL,
  `proveedor` int(11) NOT NULL,
  `Obra` int(11) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `ObraConcentrada` (`Obra`),
  KEY `ProveeConcentrado` (`proveedor`),
  KEY `MaterialConcentrado` (`material`),
  CONSTRAINT `MaterialConcentrado` FOREIGN KEY (`material`) REFERENCES `material` (`Idmaterial`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `ObraConcentrada` FOREIGN KEY (`Obra`) REFERENCES `obra` (`idObra`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `ProveeConcentrado` FOREIGN KEY (`proveedor`) REFERENCES `proveedormaterial` (`idproveedor`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `obramaterialproveedor`
--

LOCK TABLES `obramaterialproveedor` WRITE;
/*!40000 ALTER TABLE `obramaterialproveedor` DISABLE KEYS */;
INSERT INTO `obramaterialproveedor` VALUES (1,'Juan Perez','Roberto Hernandez',20,'2024-04-12',3,3,6),(2,'Pedro Sanchez','ALberto Ramirez',2000,'2024-04-12',8,5,3);
/*!40000 ALTER TABLE `obramaterialproveedor` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `proveedormaterial`
--

DROP TABLE IF EXISTS `proveedormaterial`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `proveedormaterial` (
  `idproveedor` int(11) NOT NULL AUTO_INCREMENT,
  `RazonSocial` varchar(250) NOT NULL,
  `AgenteVentas` varchar(250) NOT NULL,
  `direccion` varchar(250) DEFAULT NULL,
  `Telefono` varchar(20) DEFAULT NULL,
  `Correo` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`idproveedor`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `proveedormaterial`
--

LOCK TABLES `proveedormaterial` WRITE;
/*!40000 ALTER TABLE `proveedormaterial` DISABLE KEYS */;
INSERT INTO `proveedormaterial` VALUES (1,'Rysco','Ricardo Medina','Amalucan','789789','789789'),(2,'Sabino','Andrea Fernandez','Ciudad Satelite','5678','5678'),(3,'Gyn SA','Jesus Tzompantzi','México Puebla 58','456','456'),(5,'Los pinos','Armando Hernández','Av. independencia No. 14','789797','65465465'),(11,'10','10','10','10','10');
/*!40000 ALTER TABLE `proveedormaterial` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2024-08-13 11:10:40
