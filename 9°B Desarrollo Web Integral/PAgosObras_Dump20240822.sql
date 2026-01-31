-- MariaDB dump 10.19  Distrib 10.4.21-MariaDB, for Win64 (AMD64)
--
-- Host: 127.0.0.1    Database: pagosobras2024
-- ------------------------------------------------------
-- Server version	10.4.21-MariaDB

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
-- Table structure for table `contrarecibo`
--

DROP TABLE IF EXISTS `contrarecibo`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `contrarecibo` (
  `idcontrarecibo` int(11) NOT NULL AUTO_INCREMENT,
  `fecha` datetime NOT NULL,
  `obra` int(11) NOT NULL,
  `extra` varchar(145) DEFAULT NULL,
  PRIMARY KEY (`idcontrarecibo`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `contrarecibo`
--

LOCK TABLES `contrarecibo` WRITE;
/*!40000 ALTER TABLE `contrarecibo` DISABLE KEYS */;
INSERT INTO `contrarecibo` VALUES (1,'2024-04-04 00:00:00',1,''),(2,'2024-04-08 00:00:00',3,''),(4,'2024-03-12 00:00:00',2,NULL),(6,'2024-04-17 00:00:00',3,''),(7,'2024-04-14 00:00:00',2,'2'),(8,'0001-01-01 00:00:00',0,NULL),(9,'0001-01-01 00:00:00',0,NULL),(10,'0001-01-01 00:00:00',0,NULL),(12,'0001-01-01 00:00:00',0,NULL);
/*!40000 ALTER TABLE `contrarecibo` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detallecontrarecibo`
--

DROP TABLE IF EXISTS `detallecontrarecibo`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `detallecontrarecibo` (
  `iddetallecontrar` int(11) NOT NULL AUTO_INCREMENT,
  `contrarecibo` int(11) NOT NULL,
  `nota` int(11) NOT NULL,
  `total` float NOT NULL,
  `pagada` bit(1) NOT NULL,
  `Extra` varchar(90) DEFAULT NULL,
  PRIMARY KEY (`iddetallecontrar`),
  KEY `contrarecibonota` (`nota`),
  KEY `detallecontracontra` (`contrarecibo`),
  CONSTRAINT `contrarecibonota` FOREIGN KEY (`nota`) REFERENCES `notacompra` (`idnotacompra`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `detallecontracontra` FOREIGN KEY (`contrarecibo`) REFERENCES `contrarecibo` (`idcontrarecibo`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detallecontrarecibo`
--

LOCK TABLES `detallecontrarecibo` WRITE;
/*!40000 ALTER TABLE `detallecontrarecibo` DISABLE KEYS */;
INSERT INTO `detallecontrarecibo` VALUES (1,1,1,2900,'\0',NULL),(2,4,3,30402,'\0',NULL),(3,4,4,6500,'\0',NULL);
/*!40000 ALTER TABLE `detallecontrarecibo` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detallenota`
--

DROP TABLE IF EXISTS `detallenota`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `detallenota` (
  `iddetallenota` int(11) NOT NULL AUTO_INCREMENT,
  `nota` int(11) NOT NULL,
  `material` int(11) NOT NULL,
  `cantidad` int(11) NOT NULL,
  `PrecioUnitario` float NOT NULL,
  `extra` varchar(145) DEFAULT NULL,
  PRIMARY KEY (`iddetallenota`),
  KEY `detalleMaterial` (`material`),
  KEY `detallenotacompra` (`nota`),
  CONSTRAINT `detalleMaterial` FOREIGN KEY (`material`) REFERENCES `material` (`Idmaterial`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `detallenotacompra` FOREIGN KEY (`nota`) REFERENCES `notacompra` (`idnotacompra`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detallenota`
--

LOCK TABLES `detallenota` WRITE;
/*!40000 ALTER TABLE `detallenota` DISABLE KEYS */;
INSERT INTO `detallenota` VALUES (1,1,2,20,145,NULL),(2,2,6,2000,3,NULL),(3,2,4,60,130,NULL),(4,2,2,10,145,NULL),(5,3,3,20,220,NULL),(6,3,8,2000,13,NULL);
/*!40000 ALTER TABLE `detallenota` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detallepago`
--

DROP TABLE IF EXISTS `detallepago`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `detallepago` (
  `idDetallepago` int(11) NOT NULL AUTO_INCREMENT,
  `pago` int(11) NOT NULL,
  `notapaga` int(11) NOT NULL,
  `montonota` float NOT NULL,
  `extra` varchar(90) DEFAULT NULL,
  PRIMARY KEY (`idDetallepago`),
  KEY `pagoydetallepago` (`pago`),
  KEY `pagonota` (`notapaga`),
  CONSTRAINT `pagonota` FOREIGN KEY (`notapaga`) REFERENCES `detallecontrarecibo` (`nota`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `pagoydetallepago` FOREIGN KEY (`pago`) REFERENCES `pago` (`idpago`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detallepago`
--

LOCK TABLES `detallepago` WRITE;
/*!40000 ALTER TABLE `detallepago` DISABLE KEYS */;
INSERT INTO `detallepago` VALUES (1,1,1,10000,NULL),(2,2,1,12000,NULL),(8,8,3,770.15,'');
/*!40000 ALTER TABLE `detallepago` ENABLE KEYS */;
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
) ENGINE=InnoDB AUTO_INCREMENT=29 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `material`
--

LOCK TABLES `material` WRITE;
/*!40000 ALTER TABLE `material` DISABLE KEYS */;
INSERT INTO `material` VALUES (2,'Cal','Calhídra',7,'Bulto 25 kg'),(3,'Cemento','Cruz Azul',7,'Bulto 50 kg'),(4,'Varilla 3/8','Zintra',8,'Pieza de 12 mts'),(5,'Armex 1/4','Zintra',8,'Pieza de 6 mts'),(6,'Ladrillo rojo','--',10,'Pieza 20x10x4 cm'),(7,'Block ligero blanco','--',9,'pieza'),(8,'Block Macizo gris','--',9,'pieza'),(12,'UNIBLOCK ULTRA AP','UNIBLOCK',7,'bulto 40 kg'),(13,'BLOCK HUECO (8 PULGADAS)  2 HOYOS','--',9,'Pieza'),(14,'Polin de 3 pulgadas de ancho','--',13,'Pieza'),(16,'VIDRIO BLOCK DECO ROMBOS 19 X 19 X 8 CM','Index internacional',9,'pieza'),(18,'Varilla Corrugada 5/8','--',8,'pieza de 12 metros'),(19,'Alambrón','--',8,'Metro lineal'),(21,'alambre recocido','hylsa',8,'Kilogramo'),(22,'Llave','Rotoplas',17,'pieza'),(23,'manguera sanitaria','Foset',17,'Pieza 52 cm'),(24,'Tuerca','90',13,'90'),(25,'55','55',10,'55'),(27,'55','55',7,'55'),(28,'50','50',13,'50');
/*!40000 ALTER TABLE `material` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `notacompra`
--

DROP TABLE IF EXISTS `notacompra`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `notacompra` (
  `idnotacompra` int(11) NOT NULL AUTO_INCREMENT,
  `numeronota` varchar(45) NOT NULL,
  `fecha` datetime NOT NULL,
  `Obra` int(11) NOT NULL,
  `Proveedor` int(11) NOT NULL,
  `extra` varchar(90) DEFAULT NULL,
  PRIMARY KEY (`idnotacompra`),
  KEY `notaproveedor` (`Proveedor`),
  KEY `notaobra` (`Obra`),
  CONSTRAINT `notaobra` FOREIGN KEY (`Obra`) REFERENCES `obra` (`idObra`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `notaproveedor` FOREIGN KEY (`Proveedor`) REFERENCES `proveedormaterial` (`idproveedor`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `notacompra`
--

LOCK TABLES `notacompra` WRITE;
/*!40000 ALTER TABLE `notacompra` DISABLE KEYS */;
INSERT INTO `notacompra` VALUES (1,'10','0000-00-00 00:00:00',2,2,NULL),(2,'87','2024-04-06 00:00:00',1,5,NULL),(3,'100','2024-04-06 00:00:00',1,1,NULL),(4,'200','2024-03-14 00:00:00',6,2,NULL),(5,'7','2024-03-14 00:00:00',8,3,'7');
/*!40000 ALTER TABLE `notacompra` ENABLE KEYS */;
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
-- Table structure for table `pago`
--

DROP TABLE IF EXISTS `pago`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `pago` (
  `idpago` int(11) NOT NULL AUTO_INCREMENT,
  `fecha` datetime NOT NULL,
  `formapago` varchar(45) NOT NULL,
  `montopago` float NOT NULL,
  `Extra` varchar(145) DEFAULT NULL,
  PRIMARY KEY (`idpago`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `pago`
--

LOCK TABLES `pago` WRITE;
/*!40000 ALTER TABLE `pago` DISABLE KEYS */;
INSERT INTO `pago` VALUES (1,'2024-04-08 00:00:00','Transferencia',4000,NULL),(2,'2024-04-01 00:00:00','efectivo',5000,NULL),(3,'2024-04-09 00:00:00','Efectivo',1500,NULL),(4,'2024-04-08 00:00:00','999',999,'999'),(5,'2024-04-08 00:00:00','Cheque',12500,'sds'),(8,'2024-01-08 00:00:00','Cheque2',7777.88,''),(9,'2024-08-04 00:00:00','Cheque3',5555.23,NULL),(10,'2024-04-15 00:00:00','99',99,NULL);
/*!40000 ALTER TABLE `pago` ENABLE KEYS */;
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

-- Dump completed on 2024-08-22 12:52:10
