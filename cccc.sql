-- phpMyAdmin SQL Dump
-- version 3.2.0.1
-- http://www.phpmyadmin.net
--
-- Host: localhost
-- Generation Time: Feb 24, 2016 at 01:50 PM
-- Server version: 5.1.36
-- PHP Version: 5.3.0

SET SQL_MODE="NO_AUTO_VALUE_ON_ZERO";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8 */;

--
-- Database: `ccc`
--
CREATE DATABASE `ccc` DEFAULT CHARACTER SET latin1 COLLATE latin1_swedish_ci;
USE `ccc`;

-- --------------------------------------------------------

--
-- Table structure for table `agent`
--

CREATE TABLE IF NOT EXISTS `agent` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `name` text NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=6 ;

--
-- Dumping data for table `agent`
--

INSERT INTO `agent` (`id`, `name`) VALUES
(5, 'agent4'),
(2, 'agent1'),
(3, 'agent2'),
(4, 'agent3');

-- --------------------------------------------------------

--
-- Table structure for table `clustertbl`
--

CREATE TABLE IF NOT EXISTS `clustertbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `cluster` text NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=4 ;

--
-- Dumping data for table `clustertbl`
--

INSERT INTO `clustertbl` (`id`, `cluster`) VALUES
(1, 'cluster 1'),
(2, 'cluster 2'),
(3, 'cluster 3');

-- --------------------------------------------------------

--
-- Table structure for table `collectortbl`
--

CREATE TABLE IF NOT EXISTS `collectortbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `name` text NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=4 ;

--
-- Dumping data for table `collectortbl`
--

INSERT INTO `collectortbl` (`id`, `name`) VALUES
(1, 'collector1'),
(3, 'collector2');

-- --------------------------------------------------------

--
-- Table structure for table `ledgertbl`
--

CREATE TABLE IF NOT EXISTS `ledgertbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `cid` text NOT NULL,
  `month` text NOT NULL,
  `payment` double NOT NULL,
  `date_` text NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=243 ;

--
-- Dumping data for table `ledgertbl`
--

INSERT INTO `ledgertbl` (`id`, `cid`, `month`, `payment`, `date_`) VALUES
(1, '1001', '02/2016', 200, '23/02/2016'),
(2, '1001', '03/2016', 0, ''),
(3, '1001', '04/2016', 0, ''),
(4, '1001', '05/2016', 0, ''),
(5, '1001', '06/2016', 0, ''),
(6, '1001', '07/2016', 0, ''),
(7, '1001', '08/2016', 0, ''),
(8, '1001', '09/2016', 0, ''),
(9, '1001', '10/2016', 0, ''),
(10, '1001', '11/2016', 0, ''),
(11, '1001', '12/2016', 0, ''),
(12, '1001', '01/2017', 0, ''),
(13, '1001', '02/2017', 0, ''),
(14, '1001', '03/2017', 0, ''),
(15, '1001', '04/2017', 0, ''),
(16, '1001', '05/2017', 0, ''),
(17, '1001', '06/2017', 0, ''),
(18, '1001', '07/2017', 0, ''),
(19, '1001', '08/2017', 0, ''),
(20, '1001', '09/2017', 0, ''),
(21, '1001', '10/2017', 0, ''),
(22, '1001', '11/2017', 0, ''),
(23, '1001', '12/2017', 0, ''),
(24, '1001', '01/2018', 0, ''),
(25, '1001', '02/2018', 0, ''),
(26, '1001', '03/2018', 0, ''),
(27, '1001', '04/2018', 0, ''),
(28, '1001', '05/2018', 0, ''),
(29, '1001', '06/2018', 0, ''),
(30, '1001', '07/2018', 0, ''),
(31, '1001', '08/2018', 0, ''),
(32, '1001', '09/2018', 0, ''),
(33, '1001', '10/2018', 0, ''),
(34, '1001', '11/2018', 0, ''),
(35, '1001', '12/2018', 0, ''),
(36, '1001', '01/2019', 0, ''),
(37, '1001', '02/2019', 0, ''),
(38, '1001', '03/2019', 0, ''),
(39, '1001', '04/2019', 0, ''),
(40, '1001', '05/2019', 0, ''),
(41, '1001', '06/2019', 0, ''),
(42, '1001', '07/2019', 0, ''),
(43, '1001', '08/2019', 0, ''),
(44, '1001', '09/2019', 0, ''),
(45, '1001', '10/2019', 0, ''),
(46, '1001', '11/2019', 0, ''),
(47, '1001', '12/2019', 0, ''),
(48, '1001', '01/2020', 0, ''),
(49, '1001', '02/2020', 0, ''),
(50, '1001', '03/2020', 0, ''),
(51, '1001', '04/2020', 0, ''),
(52, '1001', '05/2020', 0, ''),
(53, '1001', '06/2020', 0, ''),
(54, '1001', '07/2020', 0, ''),
(55, '1001', '08/2020', 0, ''),
(56, '1001', '09/2020', 0, ''),
(57, '1001', '10/2020', 0, ''),
(58, '1001', '11/2020', 0, ''),
(59, '1001', '12/2020', 0, ''),
(60, '1001', '01/2021', 0, ''),
(61, '1001', '02/2021', 0, ''),
(62, '1001', '03/2021', 0, ''),
(63, '1001', '04/2021', 0, ''),
(64, '1001', '05/2021', 0, ''),
(65, '1001', '06/2021', 0, ''),
(66, '1001', '07/2021', 0, ''),
(67, '1001', '08/2021', 0, ''),
(68, '1001', '09/2021', 0, ''),
(69, '1001', '10/2021', 0, ''),
(70, '1001', '11/2021', 0, ''),
(71, '1001', '12/2021', 0, ''),
(72, '1001', '01/2022', 0, ''),
(73, '1001', '02/2022', 0, ''),
(74, '1001', '03/2022', 0, ''),
(75, '1001', '04/2022', 0, ''),
(76, '1001', '05/2022', 0, ''),
(77, '1001', '06/2022', 0, ''),
(78, '1001', '07/2022', 0, ''),
(79, '1001', '08/2022', 0, ''),
(80, '1001', '09/2022', 0, ''),
(81, '1001', '10/2022', 0, ''),
(82, '1001', '11/2022', 0, ''),
(83, '1001', '12/2022', 0, ''),
(84, '1001', '01/2023', 0, ''),
(85, '1001', '02/2023', 0, ''),
(86, '1001', '03/2023', 0, ''),
(87, '1001', '04/2023', 0, ''),
(88, '1001', '05/2023', 0, ''),
(89, '1001', '06/2023', 0, ''),
(90, '1001', '07/2023', 0, ''),
(91, '1001', '08/2023', 0, ''),
(92, '1001', '09/2023', 0, ''),
(93, '1001', '10/2023', 0, ''),
(94, '1001', '11/2023', 0, ''),
(95, '1001', '12/2023', 0, ''),
(96, '1001', '01/2024', 0, ''),
(97, '1001', '02/2024', 0, ''),
(98, '1001', '03/2024', 0, ''),
(99, '1001', '04/2024', 0, ''),
(100, '1001', '05/2024', 0, ''),
(101, '1001', '06/2024', 0, ''),
(102, '1001', '07/2024', 0, ''),
(103, '1001', '08/2024', 0, ''),
(104, '1001', '09/2024', 0, ''),
(105, '1001', '10/2024', 0, ''),
(106, '1001', '11/2024', 0, ''),
(107, '1001', '12/2024', 0, ''),
(108, '1001', '01/2025', 0, ''),
(109, '1001', '02/2025', 0, ''),
(110, '1001', '03/2025', 0, ''),
(111, '1001', '04/2025', 0, ''),
(112, '1001', '05/2025', 0, ''),
(113, '1001', '06/2025', 0, ''),
(114, '1001', '07/2025', 0, ''),
(115, '1001', '08/2025', 0, ''),
(116, '1001', '09/2025', 0, ''),
(117, '1001', '10/2025', 0, ''),
(118, '1001', '11/2025', 0, ''),
(119, '1001', '12/2025', 0, ''),
(120, '1001', '01/2026', 0, ''),
(121, '1001', '02/2026', 0, ''),
(123, '1002', '05/2016', 100, '23/04/2016'),
(122, '1002', '04/2016', 100, '23/04/2016'),
(124, '1002', '06/2016', 0, ''),
(125, '1002', '07/2016', 0, ''),
(126, '1002', '08/2016', 0, ''),
(127, '1002', '09/2016', 0, ''),
(128, '1002', '10/2016', 0, ''),
(129, '1002', '11/2016', 0, ''),
(130, '1002', '12/2016', 0, ''),
(131, '1002', '01/2017', 0, ''),
(132, '1002', '02/2017', 0, ''),
(133, '1002', '03/2017', 0, ''),
(134, '1002', '04/2017', 0, ''),
(135, '1002', '05/2017', 0, ''),
(136, '1002', '06/2017', 0, ''),
(137, '1002', '07/2017', 0, ''),
(138, '1002', '08/2017', 0, ''),
(139, '1002', '09/2017', 0, ''),
(140, '1002', '10/2017', 0, ''),
(141, '1002', '11/2017', 0, ''),
(142, '1002', '12/2017', 0, ''),
(143, '1002', '01/2018', 0, ''),
(144, '1002', '02/2018', 0, ''),
(145, '1002', '03/2018', 0, ''),
(146, '1002', '04/2018', 0, ''),
(147, '1002', '05/2018', 0, ''),
(148, '1002', '06/2018', 0, ''),
(149, '1002', '07/2018', 0, ''),
(150, '1002', '08/2018', 0, ''),
(151, '1002', '09/2018', 0, ''),
(152, '1002', '10/2018', 0, ''),
(153, '1002', '11/2018', 0, ''),
(154, '1002', '12/2018', 0, ''),
(155, '1002', '01/2019', 0, ''),
(156, '1002', '02/2019', 0, ''),
(157, '1002', '03/2019', 0, ''),
(158, '1002', '04/2019', 0, ''),
(159, '1002', '05/2019', 0, ''),
(160, '1002', '06/2019', 0, ''),
(161, '1002', '07/2019', 0, ''),
(162, '1002', '08/2019', 0, ''),
(163, '1002', '09/2019', 0, ''),
(164, '1002', '10/2019', 0, ''),
(165, '1002', '11/2019', 0, ''),
(166, '1002', '12/2019', 0, ''),
(167, '1002', '01/2020', 0, ''),
(168, '1002', '02/2020', 0, ''),
(169, '1002', '03/2020', 0, ''),
(170, '1002', '04/2020', 0, ''),
(171, '1002', '05/2020', 0, ''),
(172, '1002', '06/2020', 0, ''),
(173, '1002', '07/2020', 0, ''),
(174, '1002', '08/2020', 0, ''),
(175, '1002', '09/2020', 0, ''),
(176, '1002', '10/2020', 0, ''),
(177, '1002', '11/2020', 0, ''),
(178, '1002', '12/2020', 0, ''),
(179, '1002', '01/2021', 0, ''),
(180, '1002', '02/2021', 0, ''),
(181, '1002', '03/2021', 0, ''),
(182, '1002', '04/2021', 0, ''),
(183, '1002', '05/2021', 0, ''),
(184, '1002', '06/2021', 0, ''),
(185, '1002', '07/2021', 0, ''),
(186, '1002', '08/2021', 0, ''),
(187, '1002', '09/2021', 0, ''),
(188, '1002', '10/2021', 0, ''),
(189, '1002', '11/2021', 0, ''),
(190, '1002', '12/2021', 0, ''),
(191, '1002', '01/2022', 0, ''),
(192, '1002', '02/2022', 0, ''),
(193, '1002', '03/2022', 0, ''),
(194, '1002', '04/2022', 0, ''),
(195, '1002', '05/2022', 0, ''),
(196, '1002', '06/2022', 0, ''),
(197, '1002', '07/2022', 0, ''),
(198, '1002', '08/2022', 0, ''),
(199, '1002', '09/2022', 0, ''),
(200, '1002', '10/2022', 0, ''),
(201, '1002', '11/2022', 0, ''),
(202, '1002', '12/2022', 0, ''),
(203, '1002', '01/2023', 0, ''),
(204, '1002', '02/2023', 0, ''),
(205, '1002', '03/2023', 0, ''),
(206, '1002', '04/2023', 0, ''),
(207, '1002', '05/2023', 0, ''),
(208, '1002', '06/2023', 0, ''),
(209, '1002', '07/2023', 0, ''),
(210, '1002', '08/2023', 0, ''),
(211, '1002', '09/2023', 0, ''),
(212, '1002', '10/2023', 0, ''),
(213, '1002', '11/2023', 0, ''),
(214, '1002', '12/2023', 0, ''),
(215, '1002', '01/2024', 0, ''),
(216, '1002', '02/2024', 0, ''),
(217, '1002', '03/2024', 0, ''),
(218, '1002', '04/2024', 0, ''),
(219, '1002', '05/2024', 0, ''),
(220, '1002', '06/2024', 0, ''),
(221, '1002', '07/2024', 0, ''),
(222, '1002', '08/2024', 0, ''),
(223, '1002', '09/2024', 0, ''),
(224, '1002', '10/2024', 0, ''),
(225, '1002', '11/2024', 0, ''),
(226, '1002', '12/2024', 0, ''),
(227, '1002', '01/2025', 0, ''),
(228, '1002', '02/2025', 0, ''),
(229, '1002', '03/2025', 0, ''),
(230, '1002', '04/2025', 0, ''),
(231, '1002', '05/2025', 0, ''),
(232, '1002', '06/2025', 0, ''),
(233, '1002', '07/2025', 0, ''),
(234, '1002', '08/2025', 0, ''),
(235, '1002', '09/2025', 0, ''),
(236, '1002', '10/2025', 0, ''),
(237, '1002', '11/2025', 0, ''),
(238, '1002', '12/2025', 0, ''),
(239, '1002', '01/2026', 0, ''),
(240, '1002', '02/2026', 0, ''),
(241, '1002', '03/2026', 0, ''),
(242, '1002', '04/2026', 0, '');

-- --------------------------------------------------------

--
-- Table structure for table `membertbl`
--

CREATE TABLE IF NOT EXISTS `membertbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `fname` text NOT NULL,
  `mname` text NOT NULL,
  `lname` text NOT NULL,
  `sex` text NOT NULL,
  `pbirth` text NOT NULL,
  `dbirth` text NOT NULL,
  `age` int(11) NOT NULL,
  `nationality` text NOT NULL,
  `cstatus` text NOT NULL,
  `phone` text NOT NULL,
  `resAdd` text NOT NULL,
  `resBgry` text NOT NULL,
  `resPrk` text NOT NULL,
  `offAdd` text NOT NULL,
  `occupation` text NOT NULL,
  `Des_Bus_Occ` text NOT NULL,
  `term` text NOT NULL,
  `occAdd` text NOT NULL,
  `cperson` text NOT NULL,
  `cnumber` text NOT NULL,
  `plan` text NOT NULL,
  `cocolife` tinyint(1) NOT NULL,
  `height` text NOT NULL,
  `weight` text NOT NULL,
  `tin` text NOT NULL,
  `sss` text NOT NULL,
  `gsis` text NOT NULL,
  `edate` text NOT NULL,
  `member` text NOT NULL,
  `collector` text NOT NULL,
  `agent` text NOT NULL,
  `subagent` text NOT NULL,
  `upgrade` tinyint(1) NOT NULL,
  `cocoFrom` text NOT NULL,
  `cocoTo` text NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=1003 ;

--
-- Dumping data for table `membertbl`
--

INSERT INTO `membertbl` (`id`, `fname`, `mname`, `lname`, `sex`, `pbirth`, `dbirth`, `age`, `nationality`, `cstatus`, `phone`, `resAdd`, `resBgry`, `resPrk`, `offAdd`, `occupation`, `Des_Bus_Occ`, `term`, `occAdd`, `cperson`, `cnumber`, `plan`, `cocolife`, `height`, `weight`, `tin`, `sss`, `gsis`, `edate`, `member`, `collector`, `agent`, `subagent`, `upgrade`, `cocoFrom`, `cocoTo`) VALUES
(1001, 'RC', 'RC', 'RC', 'MALE', 'RC', '23/02/1990', 26, 'RC', 'SINGLE', 'rc', 'TAGUM', 'APOKON', 'RESERVOIR', 'TAGUM', 'Employed', 'NONE', '1', 'NONE', 'NONE', 'NONE', 'PLAN 2', 1, '1', '1', '1', '1', '1', '23/02/2016', 'member1', 'collector1', 'agent2', 'agent1', 0, '23/02/2016', '23/02/2017'),
(1002, 'RC', 'ALCANO', 'FAJARDO', 'MALE', 'TAGUM CITY', '26/05/1994', 21, 'FILIPINO', 'SINGLE', '09203913758', 'TAGUM', 'APOKON', 'RESERVOIR', 'TAGUM CITY', 'Employed', 'DANCER', '4YRS', 'TAGUM CITY', 'RAY D BAN', '09187085596', 'PLAN 1 A', 1, '159cm', '209', '12345', '12345', '12345', '23/04/2016', 'member3', 'collector1', 'agent3', '', 0, '23/04/2016', '23/04/2017');

-- --------------------------------------------------------

--
-- Table structure for table `memclustertbl`
--

CREATE TABLE IF NOT EXISTS `memclustertbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `cid` text NOT NULL,
  `cluster` text NOT NULL,
  `status` text NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=6 ;

--
-- Dumping data for table `memclustertbl`
--

INSERT INTO `memclustertbl` (`id`, `cid`, `cluster`, `status`) VALUES
(5, '1002', 'cluster 1', 'dead'),
(2, '1001', 'cluster 1', 'active'),
(4, '1003', 'cluster 1', 'dead');

-- --------------------------------------------------------

--
-- Table structure for table `memreporttbl`
--

CREATE TABLE IF NOT EXISTS `memreporttbl` (
  `id` text NOT NULL,
  `ma` text NOT NULL,
  `name` text NOT NULL,
  `mem` text NOT NULL,
  `agent` text NOT NULL,
  `plan` text NOT NULL,
  `lmp` text NOT NULL,
  `nomp` int(11) NOT NULL,
  `ldp` text NOT NULL,
  `um` text NOT NULL,
  `pd` double NOT NULL,
  `cn` text NOT NULL,
  `city` text NOT NULL,
  `brgy` text NOT NULL,
  `prk` text NOT NULL
) ENGINE=MyISAM DEFAULT CHARSET=latin1;

--
-- Dumping data for table `memreporttbl`
--

INSERT INTO `memreporttbl` (`id`, `ma`, `name`, `mem`, `agent`, `plan`, `lmp`, `nomp`, `ldp`, `um`, `pd`, `cn`, `city`, `brgy`, `prk`) VALUES
('1001', '23/02/2016', 'RC RC R.', 'member1', 'agent2', 'PLAN 2=200', 'February', 1, '23/02/2016', '', 0, 'rc', 'TAGUM', 'APOKON', 'RESERVOIR'),
('1002', '23/04/2016', 'FAJARDO RC A.', 'member1', 'agent3', 'PLAN 1 A=100', 'May', 2, '23/04/2016', '', 0, '09203913758', 'TAGUM', 'APOKON', 'RESERVOIR');

-- --------------------------------------------------------

--
-- Table structure for table `paymenttbl`
--

CREATE TABLE IF NOT EXISTS `paymenttbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `cid` text NOT NULL,
  `payment` double NOT NULL,
  `com` double NOT NULL,
  `orc` double NOT NULL,
  `colfee` double NOT NULL,
  `date_` text NOT NULL,
  `ornum` text NOT NULL,
  `payby` text NOT NULL,
  `adv` tinyint(1) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=8 ;

--
-- Dumping data for table `paymenttbl`
--

INSERT INTO `paymenttbl` (`id`, `cid`, `payment`, `com`, `orc`, `colfee`, `date_`, `ornum`, `payby`, `adv`) VALUES
(1, '1001', 200, 90, 20, 10, '23/02/2016', '1', 'Collector', 0),
(2, '1002', 100, 28, 0, 10, '23/02/2016', '32', 'Collector', 0),
(3, '1002', 100, 28, 0, 10, '23/02/2016', '32', 'Collector', 0),
(4, '1001', 500, 100, 25, 0, '24/02/2016', '2', 'Cashier', 0),
(6, '1001', 100, 0, 0, 0, '24/02/2016', '123', 'Cashier', 0),
(7, '1001', 100, 0, 0, 0, '24/02/2016', '23', 'Cashier', 0);

-- --------------------------------------------------------

--
-- Table structure for table `plantbl`
--

CREATE TABLE IF NOT EXISTS `plantbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `plan` text NOT NULL,
  `pay` double NOT NULL,
  `com` double NOT NULL,
  `orc` double NOT NULL,
  `cf` double NOT NULL,
  `pay1` double NOT NULL,
  `com1` double NOT NULL,
  `orc1` double NOT NULL,
  `cf1` double NOT NULL,
  `pay2` double NOT NULL,
  `com2` double NOT NULL,
  `orc2` double NOT NULL,
  `cf2` double NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=13 ;

--
-- Dumping data for table `plantbl`
--

INSERT INTO `plantbl` (`id`, `plan`, `pay`, `com`, `orc`, `cf`, `pay1`, `com1`, `orc1`, `cf1`, `pay2`, `com2`, `orc2`, `cf2`) VALUES
(12, 'PLAN 1 A', 100, 28, 0, 10, 100, 10, 0, 10, 100, 0, 0, 10),
(9, 'PLAN 1 B', 100, 28, 0, 10, 100, 10, 0, 10, 100, 0, 0, 10),
(10, 'PLAN 2', 200, 90, 20, 10, 200, 90, 20, 10, 0, 0, 0, 0);

-- --------------------------------------------------------

--
-- Table structure for table `reporttbl`
--

CREATE TABLE IF NOT EXISTS `reporttbl` (
  `month` text NOT NULL,
  `amt1` text NOT NULL,
  `date1` text NOT NULL,
  `amt2` text NOT NULL,
  `date2` text NOT NULL,
  `amt3` text NOT NULL,
  `date3` text NOT NULL,
  `amt4` text NOT NULL,
  `date4` text NOT NULL,
  `amt5` text NOT NULL,
  `date5` text NOT NULL,
  `amt6` text NOT NULL,
  `date6` text NOT NULL,
  `amt7` text NOT NULL,
  `date7` text NOT NULL,
  `amt8` text NOT NULL,
  `date8` text NOT NULL,
  `amt9` text NOT NULL,
  `date9` text NOT NULL,
  `amt10` text NOT NULL,
  `date10` text NOT NULL
) ENGINE=MyISAM DEFAULT CHARSET=latin1;

--
-- Dumping data for table `reporttbl`
--

INSERT INTO `reporttbl` (`month`, `amt1`, `date1`, `amt2`, `date2`, `amt3`, `date3`, `amt4`, `date4`, `amt5`, `date5`, `amt6`, `date6`, `amt7`, `date7`, `amt8`, `date8`, `amt9`, `date9`, `amt10`, `date10`) VALUES
('JAN', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('FEB', '200', '23/02/2016', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('MAR', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('APR', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('MAY', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('JUNE', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('JULY', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('AUG', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('SEP', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('OCT', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('NOV', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''),
('DEC', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '');

-- --------------------------------------------------------

--
-- Table structure for table `seniortbl`
--

CREATE TABLE IF NOT EXISTS `seniortbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `fname` text NOT NULL,
  `mname` text NOT NULL,
  `lname` text NOT NULL,
  `sex` text NOT NULL,
  `pbirth` text NOT NULL,
  `dbirth` text NOT NULL,
  `age` int(11) NOT NULL,
  `nationality` text NOT NULL,
  `cstatus` text NOT NULL,
  `phone` text NOT NULL,
  `resAdd` text NOT NULL,
  `resBgry` text NOT NULL,
  `resPrk` text NOT NULL,
  `offAdd` text NOT NULL,
  `occupation` text NOT NULL,
  `Des_Bus_Occ` text NOT NULL,
  `term` text NOT NULL,
  `occAdd` text NOT NULL,
  `cperson` text NOT NULL,
  `cnumber` text NOT NULL,
  `plan` text NOT NULL,
  `cocolife` tinyint(1) NOT NULL,
  `height` text NOT NULL,
  `weight` text NOT NULL,
  `tin` text NOT NULL,
  `sss` text NOT NULL,
  `gsis` text NOT NULL,
  `edate` text NOT NULL,
  `member` text NOT NULL,
  `collector` text NOT NULL,
  `agent` text NOT NULL,
  `subagent` text NOT NULL,
  `upgrade` tinyint(1) NOT NULL,
  `cocoFrom` text NOT NULL,
  `cocoTo` text NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=1004 ;

--
-- Dumping data for table `seniortbl`
--

INSERT INTO `seniortbl` (`id`, `fname`, `mname`, `lname`, `sex`, `pbirth`, `dbirth`, `age`, `nationality`, `cstatus`, `phone`, `resAdd`, `resBgry`, `resPrk`, `offAdd`, `occupation`, `Des_Bus_Occ`, `term`, `occAdd`, `cperson`, `cnumber`, `plan`, `cocolife`, `height`, `weight`, `tin`, `sss`, `gsis`, `edate`, `member`, `collector`, `agent`, `subagent`, `upgrade`, `cocoFrom`, `cocoTo`) VALUES
(1001, 'S', 'S', 'S', 'MALE', 'S', '24/02/1940', 76, 'S', 'SINGLE', 's', 'S', 'S', 'S', 'S', 'Employed', 'S', 'S', 'S', 'S', 's', 'plan 500', 1, '1', '11', '1', '1', '1', '24/02/2016', 'member1', 'collector1', 'agent2', 'agent3', 0, '24/02/2016', '24/02/2017'),
(1002, 'A', 'A', 'A', 'MALE', 'A', '24/02/1920', 96, 'A', 'WIDOWED', 'a', 'A', 'A', 'A', 'A', 'Employed', 'A', 'A', 'A', 'A', 'a', 'plan 500', 1, 'a', 'a', 'a', 'a', 'a', '24/02/2016', 'member2', 'collector1', 'agent3', 'agent4', 0, '24/02/2017', '24/02/2018'),
(1003, 'B', 'B', 'B', 'MALE', 'B', '24/02/1920', 96, 'B', 'SINGLE', 'b', 'B', 'B', 'B', 'B', 'Employed', 'B', 'B', 'B', 'B', 'b', 'plan 500', 1, '1', '11', '1', '1', '1', '24/02/2016', 'member2', 'collector2', 'agent1', 'agent2', 0, '24/02/2016', '24/02/2017');

-- --------------------------------------------------------

--
-- Table structure for table `senledtbl`
--

CREATE TABLE IF NOT EXISTS `senledtbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `cid` text NOT NULL,
  `payfor` text NOT NULL,
  `payment` double NOT NULL,
  `date_` text NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=4 ;

--
-- Dumping data for table `senledtbl`
--

INSERT INTO `senledtbl` (`id`, `cid`, `payfor`, `payment`, `date_`) VALUES
(3, '1001', '1002', 100, '24/02/2016'),
(2, '1001', '1003', 100, '24/02/2016');

-- --------------------------------------------------------

--
-- Table structure for table `splantbl`
--

CREATE TABLE IF NOT EXISTS `splantbl` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `plan` text NOT NULL,
  `pay` double NOT NULL,
  `com` double NOT NULL,
  `orc` double NOT NULL,
  `paydiv` double NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=6 ;

--
-- Dumping data for table `splantbl`
--

INSERT INTO `splantbl` (`id`, `plan`, `pay`, `com`, `orc`, `paydiv`) VALUES
(2, 'plan 500', 500, 100, 25, 100),
(5, 'plan 1000', 1000, 200, 25, 150);

-- --------------------------------------------------------

--
-- Table structure for table `upline`
--

CREATE TABLE IF NOT EXISTS `upline` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `name` text NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM  DEFAULT CHARSET=latin1 AUTO_INCREMENT=5 ;

--
-- Dumping data for table `upline`
--

INSERT INTO `upline` (`id`, `name`) VALUES
(1, 'member1'),
(3, 'member2'),
(4, 'member3');
