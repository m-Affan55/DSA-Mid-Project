-- MySQL dump 10.13  Distrib 8.0.42, for Win64 (x86_64)
--
-- Host: localhost    Database: feed_management
-- ------------------------------------------------------
-- Server version	8.0.42

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `comments`
--

DROP TABLE IF EXISTS `comments`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `comments` (
  `comment_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `post_id` int NOT NULL,
  `comment_text` text NOT NULL,
  `timestamp` datetime DEFAULT NULL,
  PRIMARY KEY (`comment_id`),
  KEY `user_id` (`user_id`),
  KEY `post_id` (`post_id`),
  CONSTRAINT `comments_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE,
  CONSTRAINT `comments_ibfk_2` FOREIGN KEY (`post_id`) REFERENCES `posts` (`post_id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=30 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `comments`
--

LOCK TABLES `comments` WRITE;
/*!40000 ALTER TABLE `comments` DISABLE KEYS */;
INSERT INTO `comments` VALUES (4,1,9,'nadia g meri soni ggg','2025-11-22 22:18:27'),(5,1,6,'helo','2025-11-23 05:13:59'),(6,3,4,'amazing','2025-11-23 19:34:08'),(7,3,6,'found informative','2025-11-23 19:34:19'),(13,1,8,'what?','2025-11-24 00:20:58'),(14,1,9,'g g g g g','2025-11-24 00:52:50'),(15,1,7,'ye kaya tha?','2025-11-24 00:58:10'),(16,8,8,'i got it','2025-11-24 00:59:50'),(17,8,9,'fazool','2025-11-24 01:00:03'),(18,1,7,'helo g','2025-11-24 11:53:24'),(19,1,8,'wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwuwjiwiwjwkkkwkkfuck','2025-11-24 11:54:17'),(20,1,9,'thanks for comments','2025-11-24 17:08:41'),(21,1,9,'i like the comments','2025-11-24 17:08:51'),(22,1,13,'good to see u back','2025-11-24 17:30:30'),(24,10,14,'Thanks Brother You made my Day!','2025-11-24 19:07:24'),(25,8,14,'brother Thats all i need !','2025-11-24 19:08:08'),(26,11,15,'FR','2025-11-24 21:12:44'),(27,10,15,'INDEED BRO!','2025-11-24 21:13:11'),(28,1,2,'Alhumdullilah','2025-11-24 22:24:30'),(29,10,17,'don\'t let us leave farhan bhai :/','2025-11-24 22:35:21');
/*!40000 ALTER TABLE `comments` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `friend_requests`
--

DROP TABLE IF EXISTS `friend_requests`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `friend_requests` (
  `request_id` int NOT NULL AUTO_INCREMENT,
  `from_user_id` int NOT NULL,
  `to_user_id` int NOT NULL,
  `status` enum('pending','accepted','rejected') DEFAULT 'pending',
  `sent_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `responded_at` timestamp NULL DEFAULT NULL,
  PRIMARY KEY (`request_id`),
  UNIQUE KEY `unique_pending_request` (`from_user_id`,`to_user_id`,`status`),
  KEY `to_user_id` (`to_user_id`),
  CONSTRAINT `friend_requests_ibfk_1` FOREIGN KEY (`from_user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE,
  CONSTRAINT `friend_requests_ibfk_2` FOREIGN KEY (`to_user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=47 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `friend_requests`
--

LOCK TABLES `friend_requests` WRITE;
/*!40000 ALTER TABLE `friend_requests` DISABLE KEYS */;
INSERT INTO `friend_requests` VALUES (1,1,3,'accepted','2025-11-22 23:10:29','2025-11-23 14:43:40'),(2,1,2,'rejected','2025-11-22 23:10:32','2025-11-23 15:08:33'),(3,2,1,'accepted','2025-11-23 00:00:28','2025-11-23 14:00:14'),(4,2,3,'accepted','2025-11-23 00:00:29','2025-11-23 14:37:41'),(5,3,2,'accepted','2025-11-23 00:08:13','2025-11-23 16:35:02'),(6,3,1,'accepted','2025-11-23 00:08:18','2025-11-23 14:08:33'),(7,4,1,'rejected','2025-11-23 13:52:08','2025-11-23 14:15:57'),(8,4,3,'accepted','2025-11-23 13:52:10','2025-11-23 15:06:59'),(9,1,4,'pending','2025-11-23 14:15:46',NULL),(10,2,4,'accepted','2025-11-23 14:22:28','2025-11-24 14:34:26'),(11,4,1,'accepted','2025-11-23 14:28:37','2025-11-23 14:49:42'),(12,4,2,'accepted','2025-11-23 14:30:15','2025-11-23 16:35:04'),(14,3,4,'accepted','2025-11-23 14:31:29','2025-11-24 14:34:24'),(16,5,4,'pending','2025-11-23 14:50:34',NULL),(18,5,2,'accepted','2025-11-23 15:05:51','2025-11-23 16:35:19'),(19,5,1,'accepted','2025-11-23 15:09:50','2025-11-23 15:34:42'),(20,5,3,'accepted','2025-11-23 15:09:51','2025-11-23 16:51:03'),(21,6,3,'rejected','2025-11-23 15:10:41','2025-11-23 16:51:08'),(22,6,5,'pending','2025-11-23 15:10:42',NULL),(23,6,4,'pending','2025-11-23 15:10:53',NULL),(24,6,2,'accepted','2025-11-23 15:11:42','2025-11-23 16:36:30'),(25,1,6,'accepted','2025-11-23 15:34:34','2025-11-23 17:19:55'),(26,1,7,'accepted','2025-11-23 17:03:03','2025-11-24 12:47:27'),(27,7,6,'accepted','2025-11-23 17:23:59','2025-11-23 17:25:18'),(28,7,3,'pending','2025-11-23 17:24:00',NULL),(29,1,8,'rejected','2025-11-23 20:19:35','2025-11-24 12:54:16'),(30,3,8,'accepted','2025-11-24 12:42:21','2025-11-24 12:54:12'),(31,4,7,'accepted','2025-11-24 12:44:40','2025-11-24 14:31:49'),(32,7,8,'accepted','2025-11-24 12:47:39','2025-11-24 12:54:09'),(33,7,5,'pending','2025-11-24 12:47:42',NULL),(34,9,8,'accepted','2025-11-24 12:53:39','2025-11-24 12:54:07'),(35,1,9,'accepted','2025-11-24 13:56:47','2025-11-24 17:34:20'),(36,4,8,'pending','2025-11-24 14:34:11',NULL),(37,4,10,'pending','2025-11-24 14:34:17',NULL),(38,11,1,'accepted','2025-11-24 16:29:01','2025-11-24 16:30:18'),(39,11,5,'pending','2025-11-24 16:29:05',NULL),(40,10,1,'rejected','2025-11-24 16:29:22','2025-11-24 17:24:54'),(41,1,8,'pending','2025-11-24 16:33:19',NULL),(42,1,10,'pending','2025-11-24 17:25:10',NULL),(43,7,2,'pending','2025-11-24 17:33:32',NULL),(44,7,11,'pending','2025-11-24 17:33:35',NULL),(45,7,9,'accepted','2025-11-24 17:33:44','2025-11-24 17:34:17'),(46,9,4,'pending','2025-11-24 17:34:24',NULL);
/*!40000 ALTER TABLE `friend_requests` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `friends`
--

DROP TABLE IF EXISTS `friends`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `friends` (
  `friend_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `friend_user_id` int NOT NULL,
  `added_at` datetime DEFAULT NULL,
  PRIMARY KEY (`friend_id`),
  UNIQUE KEY `user_id` (`user_id`,`friend_user_id`),
  KEY `friend_user_id` (`friend_user_id`),
  CONSTRAINT `friends_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE,
  CONSTRAINT `friends_ibfk_2` FOREIGN KEY (`friend_user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=25 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `friends`
--

LOCK TABLES `friends` WRITE;
/*!40000 ALTER TABLE `friends` DISABLE KEYS */;
INSERT INTO `friends` VALUES (1,1,2,'2025-11-23 19:00:14'),(2,1,3,'2025-11-23 19:08:33'),(3,3,2,'2025-11-23 19:37:41'),(4,3,1,'2025-11-23 19:43:40'),(5,1,4,'2025-11-23 19:49:42'),(6,3,4,'2025-11-23 20:06:59'),(7,1,5,'2025-11-23 20:34:42'),(8,2,3,'2025-11-23 21:35:02'),(9,2,4,'2025-11-23 21:35:04'),(10,2,5,'2025-11-23 21:35:19'),(11,2,6,'2025-11-23 21:36:30'),(12,3,5,'2025-11-23 21:51:03'),(13,6,1,'2025-11-23 22:19:55'),(14,6,7,'2025-11-23 22:25:18'),(15,7,1,'2025-11-24 17:47:27'),(16,8,9,'2025-11-24 17:54:07'),(17,8,7,'2025-11-24 17:54:09'),(18,8,3,'2025-11-24 17:54:12'),(19,7,4,'2025-11-24 19:31:49'),(20,4,3,'2025-11-24 19:34:24'),(21,4,2,'2025-11-24 19:34:27'),(22,1,11,'2025-11-24 21:30:18'),(23,9,7,'2025-11-24 22:34:17'),(24,9,1,'2025-11-24 22:34:20');
/*!40000 ALTER TABLE `friends` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `likes`
--

DROP TABLE IF EXISTS `likes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `likes` (
  `like_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `post_id` int NOT NULL,
  PRIMARY KEY (`like_id`),
  UNIQUE KEY `user_id` (`user_id`,`post_id`),
  KEY `post_id` (`post_id`),
  CONSTRAINT `likes_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE,
  CONSTRAINT `likes_ibfk_2` FOREIGN KEY (`post_id`) REFERENCES `posts` (`post_id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=68 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `likes`
--

LOCK TABLES `likes` WRITE;
/*!40000 ALTER TABLE `likes` DISABLE KEYS */;
INSERT INTO `likes` VALUES (64,1,2),(30,1,4),(35,1,7),(50,1,8),(37,1,9),(54,1,10),(52,1,13),(59,1,14),(60,1,15),(36,2,7),(42,3,4),(43,3,6),(53,8,11),(58,8,14),(65,9,2),(66,9,17),(57,10,14),(63,10,15),(67,10,17),(56,11,14),(61,11,15);
/*!40000 ALTER TABLE `likes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `posts`
--

DROP TABLE IF EXISTS `posts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `posts` (
  `post_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `description` text,
  `keywords` varchar(50) DEFAULT NULL,
  `timestamp` datetime DEFAULT NULL,
  PRIMARY KEY (`post_id`),
  KEY `user_id` (`user_id`),
  CONSTRAINT `posts_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=18 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `posts`
--

LOCK TABLES `posts` WRITE;
/*!40000 ALTER TABLE `posts` DISABLE KEYS */;
INSERT INTO `posts` VALUES (2,1,'hey, i gained 10kg','gym','2025-11-21 03:59:13'),(4,2,'i am dev','dev','2025-11-21 21:04:29'),(6,1,'i ghoust at you','ghoust','2025-11-22 13:21:56'),(7,1,'hellllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllooooooooooooooooooooooooooooooooooooooo','helo','2025-11-22 13:25:00'),(8,1,'jajsjsos','random','2025-11-22 16:04:19'),(9,1,'nadia gggggggggggg','nadia','2025-11-22 18:10:29'),(10,6,'This is my first post the day is ok today','vlog','2025-11-23 22:34:08'),(11,8,'finish nadia trend','nadia','2025-11-24 01:02:51'),(12,1,'i have insta addiction','insta','2025-11-24 01:04:54'),(13,8,'i am hacker','hacker','2025-11-24 01:06:40'),(14,11,'Always work as hard as you can push your self and never give UP!','motivation','2025-11-24 19:06:37'),(15,1,'kholi is the best player','king','2025-11-24 21:12:09'),(16,1,'machine learning is worthfull learning','skill','2025-11-24 21:15:38'),(17,9,'this is my last post','bye','2025-11-24 22:34:45');
/*!40000 ALTER TABLE `posts` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `bio` text,
  `created_at` datetime DEFAULT NULL,
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `username` (`username`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'affan231','pmWkWSBCL51Bfkhn79xPuKBKHz//H6B+mY6G9/eieuM=','kholi fan','2025-11-20 21:03:33'),(2,'huzafa','m4cVEjJ8Cc6R3WSbP5amO3QI7yZ8jMVxARTmKXMMth8=','hey','2025-11-20 21:45:51'),(3,'ali909','sSP5WlV4rC/7VxrbP9YLAj6SUSjR71v5F6c6j6PRNqQ=','cat','2025-11-23 02:32:56'),(4,'moiz','KsmmdGrKVDr43/OYlM/oFzr7oh6wHG+uM9UpRyIoVe8=','helo','2025-11-23 18:51:50'),(5,'fakhar','W9296nlLWsHr12xZh+Zm7APMP3DwcnYlNVC6e7iHbMA=','fakherPak','2025-11-23 19:50:13'),(6,'ahmad','yPSKaGSdHK4Uf7iv1UgB4+gmIkZcmP8e4pB12iwgHXg=','ahm','2025-11-23 20:10:26'),(7,'nadia','Vpx/C0HOlklgKgIYzQLtCwo9kxMDKUUcx4K339p5znE=','Nadia gggggggg','2025-11-23 21:54:44'),(8,'cheema','9uCh4qxBlFqap/+KiqoM68EqO8yYGpKa1c+BCgkOEa4=','cheeku','2025-11-24 00:59:19'),(9,'farhan','kac/2AarLABcE7TcGRMKiE6Qneo/ctRuMCZv4aH1iNg=','legend','2025-11-24 17:53:15'),(10,'saad','qHHEen9IoSs4qZTkipZZ+rXWN289vON1Wby2F+/oZi0=','kind','2025-11-24 19:03:22'),(11,'umer','pmWkWSBCL51Bfkhn79xPuKBKHz//H6B+mY6G9/eieuM=','humble','2025-11-24 19:04:09');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-11-24 23:26:55
