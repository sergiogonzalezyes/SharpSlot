-- =============================================
-- SharpSlot Seed Data
-- =============================================
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

-- Payment Types
INSERT INTO PaymentTypes (PaymentTypeName) VALUES
('Cash'),
('Credit Card'),
('Debit Card'),
('Venmo');

-- Services
INSERT INTO Services (ServiceName, ServiceDescription, ServicePrice, ServiceDuration) VALUES
('Classic Haircut',       'Clean scissor or clipper cut tailored to your style',           25.00, '30 min'),
('Skin Fade',             'Seamless fade from skin to your desired length on top',          35.00, '45 min'),
('Beard Trim',            'Shaped and lined beard to complement your look',                 15.00, '20 min'),
('Hot Towel Shave',       'Traditional straight razor shave with hot towel treatment',      40.00, '35 min'),
('Hair & Beard Combo',    'Full haircut plus beard trim in one session',                    45.00, '60 min'),
('Kids Cut (12 & Under)', 'Gentle, fun cut shaped for the little ones',                    20.00, '25 min');

-- BarberService — link all staff to all services
-- UserId 1 = admin, 2 = barber1 (James), 4 = marcus
-- Barber1 (James): enables most services
INSERT INTO BarberServices (BarberUserId, ServiceId, Status) VALUES
(2, 1, 'Enabled'),   -- Classic Haircut
(2, 2, 'Enabled'),   -- Skin Fade
(2, 3, 'Enabled'),   -- Beard Trim
(2, 4, 'Disabled'),  -- Hot Towel Shave
(2, 5, 'Enabled'),   -- Hair & Beard Combo
(2, 6, 'Enabled');   -- Kids Cut

-- Marcus: specializes in fades and shaves
INSERT INTO BarberServices (BarberUserId, ServiceId, Status) VALUES
(4, 1, 'Enabled'),   -- Classic Haircut
(4, 2, 'Enabled'),   -- Skin Fade
(4, 3, 'Enabled'),   -- Beard Trim
(4, 4, 'Enabled'),   -- Hot Towel Shave
(4, 5, 'Enabled'),   -- Hair & Beard Combo
(4, 6, 'Disabled');  -- Kids Cut

-- Admin: all enabled
INSERT INTO BarberServices (BarberUserId, ServiceId, Status) VALUES
(1, 1, 'Enabled'),
(1, 2, 'Enabled'),
(1, 3, 'Enabled'),
(1, 4, 'Enabled'),
(1, 5, 'Enabled'),
(1, 6, 'Enabled');

-- =============================================
-- Schedules — hourly slots 9am-5pm
-- Barber1 (James, UserId=2): Mon-Fri last week + this week
-- Marcus (UserId=4): Tue-Sat last week + this week
-- =============================================

-- Helper: past week (2026-04-06 Mon through 2026-04-10 Fri)
-- Barber1 - past Mon
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(2, 'Monday',    '2026-04-06 09:00', '2026-04-06 10:00', 'Unavailable'),
(2, 'Monday',    '2026-04-06 10:00', '2026-04-06 11:00', 'Unavailable'),
(2, 'Monday',    '2026-04-06 11:00', '2026-04-06 12:00', 'Unavailable'),
(2, 'Monday',    '2026-04-06 13:00', '2026-04-06 14:00', 'Unavailable'),
(2, 'Monday',    '2026-04-06 14:00', '2026-04-06 15:00', 'Unavailable'),
(2, 'Monday',    '2026-04-06 15:00', '2026-04-06 16:00', 'Unavailable'),
(2, 'Monday',    '2026-04-06 16:00', '2026-04-06 17:00', 'Unavailable');

-- Barber1 - past Wed
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(2, 'Wednesday', '2026-04-08 09:00', '2026-04-08 10:00', 'Unavailable'),
(2, 'Wednesday', '2026-04-08 10:00', '2026-04-08 11:00', 'Unavailable'),
(2, 'Wednesday', '2026-04-08 11:00', '2026-04-08 12:00', 'Unavailable'),
(2, 'Wednesday', '2026-04-08 13:00', '2026-04-08 14:00', 'Unavailable'),
(2, 'Wednesday', '2026-04-08 14:00', '2026-04-08 15:00', 'Unavailable'),
(2, 'Wednesday', '2026-04-08 15:00', '2026-04-08 16:00', 'Unavailable'),
(2, 'Wednesday', '2026-04-08 16:00', '2026-04-08 17:00', 'Unavailable');

-- Barber1 - past Fri
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(2, 'Friday',    '2026-04-10 09:00', '2026-04-10 10:00', 'Unavailable'),
(2, 'Friday',    '2026-04-10 10:00', '2026-04-10 11:00', 'Unavailable'),
(2, 'Friday',    '2026-04-10 11:00', '2026-04-10 12:00', 'Unavailable'),
(2, 'Friday',    '2026-04-10 13:00', '2026-04-10 14:00', 'Unavailable'),
(2, 'Friday',    '2026-04-10 14:00', '2026-04-10 15:00', 'Unavailable'),
(2, 'Friday',    '2026-04-10 15:00', '2026-04-10 16:00', 'Unavailable'),
(2, 'Friday',    '2026-04-10 16:00', '2026-04-10 17:00', 'Unavailable');

-- Barber1 - this week: Mon Apr 13 (upcoming, mix of available/unavailable)
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(2, 'Monday',    '2026-04-13 09:00', '2026-04-13 10:00', 'Available'),
(2, 'Monday',    '2026-04-13 10:00', '2026-04-13 11:00', 'Unavailable'),
(2, 'Monday',    '2026-04-13 11:00', '2026-04-13 12:00', 'Available'),
(2, 'Monday',    '2026-04-13 13:00', '2026-04-13 14:00', 'Unavailable'),
(2, 'Monday',    '2026-04-13 14:00', '2026-04-13 15:00', 'Available'),
(2, 'Monday',    '2026-04-13 15:00', '2026-04-13 16:00', 'Available'),
(2, 'Monday',    '2026-04-13 16:00', '2026-04-13 17:00', 'Available');

-- Barber1 - Wed Apr 15
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(2, 'Wednesday', '2026-04-15 09:00', '2026-04-15 10:00', 'Available'),
(2, 'Wednesday', '2026-04-15 10:00', '2026-04-15 11:00', 'Available'),
(2, 'Wednesday', '2026-04-15 11:00', '2026-04-15 12:00', 'Available'),
(2, 'Wednesday', '2026-04-15 13:00', '2026-04-15 14:00', 'Available'),
(2, 'Wednesday', '2026-04-15 14:00', '2026-04-15 15:00', 'Available'),
(2, 'Wednesday', '2026-04-15 15:00', '2026-04-15 16:00', 'Available'),
(2, 'Wednesday', '2026-04-15 16:00', '2026-04-15 17:00', 'Available');

-- Barber1 - Fri Apr 17
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(2, 'Friday',    '2026-04-17 09:00', '2026-04-17 10:00', 'Available'),
(2, 'Friday',    '2026-04-17 10:00', '2026-04-17 11:00', 'Available'),
(2, 'Friday',    '2026-04-17 11:00', '2026-04-17 12:00', 'Available'),
(2, 'Friday',    '2026-04-17 13:00', '2026-04-17 14:00', 'Available'),
(2, 'Friday',    '2026-04-17 14:00', '2026-04-17 15:00', 'Available'),
(2, 'Friday',    '2026-04-17 15:00', '2026-04-17 16:00', 'Available'),
(2, 'Friday',    '2026-04-17 16:00', '2026-04-17 17:00', 'Available');

-- Marcus - past Tue
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(4, 'Tuesday',   '2026-04-07 09:00', '2026-04-07 10:00', 'Unavailable'),
(4, 'Tuesday',   '2026-04-07 10:00', '2026-04-07 11:00', 'Unavailable'),
(4, 'Tuesday',   '2026-04-07 11:00', '2026-04-07 12:00', 'Unavailable'),
(4, 'Tuesday',   '2026-04-07 13:00', '2026-04-07 14:00', 'Unavailable'),
(4, 'Tuesday',   '2026-04-07 14:00', '2026-04-07 15:00', 'Unavailable'),
(4, 'Tuesday',   '2026-04-07 15:00', '2026-04-07 16:00', 'Unavailable'),
(4, 'Tuesday',   '2026-04-07 16:00', '2026-04-07 17:00', 'Unavailable');

-- Marcus - past Thu
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(4, 'Thursday',  '2026-04-09 09:00', '2026-04-09 10:00', 'Unavailable'),
(4, 'Thursday',  '2026-04-09 10:00', '2026-04-09 11:00', 'Unavailable'),
(4, 'Thursday',  '2026-04-09 11:00', '2026-04-09 12:00', 'Unavailable'),
(4, 'Thursday',  '2026-04-09 13:00', '2026-04-09 14:00', 'Unavailable'),
(4, 'Thursday',  '2026-04-09 14:00', '2026-04-09 15:00', 'Unavailable'),
(4, 'Thursday',  '2026-04-09 15:00', '2026-04-09 16:00', 'Unavailable'),
(4, 'Thursday',  '2026-04-09 16:00', '2026-04-09 17:00', 'Unavailable');

-- Marcus - this week: Tue Apr 14
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(4, 'Tuesday',   '2026-04-14 09:00', '2026-04-14 10:00', 'Available'),
(4, 'Tuesday',   '2026-04-14 10:00', '2026-04-14 11:00', 'Available'),
(4, 'Tuesday',   '2026-04-14 11:00', '2026-04-14 12:00', 'Unavailable'),
(4, 'Tuesday',   '2026-04-14 13:00', '2026-04-14 14:00', 'Available'),
(4, 'Tuesday',   '2026-04-14 14:00', '2026-04-14 15:00', 'Unavailable'),
(4, 'Tuesday',   '2026-04-14 15:00', '2026-04-14 16:00', 'Available'),
(4, 'Tuesday',   '2026-04-14 16:00', '2026-04-14 17:00', 'Available');

-- Marcus - Thu Apr 17
INSERT INTO Schedules (BarberUserId, DayOfWeek, StartTime, EndTime, Status) VALUES
(4, 'Thursday',  '2026-04-17 09:00', '2026-04-17 10:00', 'Available'),
(4, 'Thursday',  '2026-04-17 10:00', '2026-04-17 11:00', 'Available'),
(4, 'Thursday',  '2026-04-17 11:00', '2026-04-17 12:00', 'Available'),
(4, 'Thursday',  '2026-04-17 13:00', '2026-04-17 14:00', 'Available'),
(4, 'Thursday',  '2026-04-17 14:00', '2026-04-17 15:00', 'Available'),
(4, 'Thursday',  '2026-04-17 15:00', '2026-04-17 16:00', 'Available'),
(4, 'Thursday',  '2026-04-17 16:00', '2026-04-17 17:00', 'Available');

-- =============================================
-- Appointments (past — reference schedule slots that are Unavailable)
-- =============================================

-- Appointment 1: John (customer1, UserId=3) with James (UserId=2), Apr 6 @ 9am, Classic Haircut, Cash
INSERT INTO Appointments (FName, LName, Email, PhoneNumber, CustomerUserId, BarberUserId, AppointmentDateTime, AppointmentEndDateTime, Status, PaymentTypeId, ServiceId, ScheduleId)
VALUES ('John', 'Doe', 'customer@sharpslot.com', '5550000003', 3, 2, '2026-04-06 09:00', '2026-04-06 09:30', 'Confirmed', 1, 1, 1);

-- Appointment 2: Maria (UserId=5) with James (UserId=2), Apr 6 @ 10am, Skin Fade, Credit Card
INSERT INTO Appointments (FName, LName, Email, PhoneNumber, CustomerUserId, BarberUserId, AppointmentDateTime, AppointmentEndDateTime, Status, PaymentTypeId, ServiceId, ScheduleId)
VALUES ('Maria', 'Garcia', 'maria@sharpslot.com', '5550000005', 5, 2, '2026-04-06 10:00', '2026-04-06 10:45', 'Confirmed', 2, 2, 2);

-- Appointment 3: Tyler (UserId=6) with Marcus (UserId=4), Apr 7 @ 9am, Beard Trim, Venmo
INSERT INTO Appointments (FName, LName, Email, PhoneNumber, CustomerUserId, BarberUserId, AppointmentDateTime, AppointmentEndDateTime, Status, PaymentTypeId, ServiceId, ScheduleId)
VALUES ('Tyler', 'Brooks', 'tyler@sharpslot.com', '5550000006', 6, 4, '2026-04-07 09:00', '2026-04-07 09:20', 'Confirmed', 4, 3, 50);

-- Appointment 4: John with Marcus, Apr 7 @ 10am, Hot Towel Shave, Cash
INSERT INTO Appointments (FName, LName, Email, PhoneNumber, CustomerUserId, BarberUserId, AppointmentDateTime, AppointmentEndDateTime, Status, PaymentTypeId, ServiceId, ScheduleId)
VALUES ('John', 'Doe', 'customer@sharpslot.com', '5550000003', 3, 4, '2026-04-07 10:00', '2026-04-07 10:35', 'Confirmed', 1, 4, 51);

-- Appointment 5: Maria with James, Apr 8 @ 11am, Hair & Beard Combo, Credit Card
INSERT INTO Appointments (FName, LName, Email, PhoneNumber, CustomerUserId, BarberUserId, AppointmentDateTime, AppointmentEndDateTime, Status, PaymentTypeId, ServiceId, ScheduleId)
VALUES ('Maria', 'Garcia', 'maria@sharpslot.com', '5550000005', 5, 2, '2026-04-08 11:00', '2026-04-08 12:00', 'Confirmed', 2, 5, 10);

-- Appointment 6: Tyler with James, Apr 10 @ 9am, Classic Haircut, Debit Card (Cancelled)
INSERT INTO Appointments (FName, LName, Email, PhoneNumber, CustomerUserId, BarberUserId, AppointmentDateTime, AppointmentEndDateTime, Status, PaymentTypeId, ServiceId, ScheduleId)
VALUES ('Tyler', 'Brooks', 'tyler@sharpslot.com', '5550000006', 6, 2, '2026-04-10 09:00', '2026-04-10 09:30', 'Cancelled', 3, 1, 15);

-- Appointment 7: John with James, Apr 13 @ 10am (upcoming/this week)
INSERT INTO Appointments (FName, LName, Email, PhoneNumber, CustomerUserId, BarberUserId, AppointmentDateTime, AppointmentEndDateTime, Status, PaymentTypeId, ServiceId, ScheduleId)
VALUES ('John', 'Doe', 'customer@sharpslot.com', '5550000003', 3, 2, '2026-04-13 10:00', '2026-04-13 10:45', 'Confirmed', 2, 2, 23);

-- Appointment 8: Maria with Marcus, Apr 14 @ 11am (upcoming)
INSERT INTO Appointments (FName, LName, Email, PhoneNumber, CustomerUserId, BarberUserId, AppointmentDateTime, AppointmentEndDateTime, Status, PaymentTypeId, ServiceId, ScheduleId)
VALUES ('Maria', 'Garcia', 'maria@sharpslot.com', '5550000005', 5, 4, '2026-04-14 11:00', '2026-04-14 11:35', 'Confirmed', 1, 4, 64);

-- =============================================
-- Notifications
-- =============================================
INSERT INTO Notifications (UserId, AppointmentId, Message, NotificationType, NotificationDateTime, NotificationStatus) VALUES
(3, 1, 'Your Classic Haircut with James Smith on Apr 6 at 9:00 AM has been confirmed.', 'Booking Confirmation', '2026-04-05 14:22:00', 'Read'),
(5, 2, 'Your Skin Fade with James Smith on Apr 6 at 10:00 AM has been confirmed.', 'Booking Confirmation', '2026-04-05 15:10:00', 'Read'),
(6, 3, 'Your Beard Trim with Marcus Johnson on Apr 7 at 9:00 AM has been confirmed.', 'Booking Confirmation', '2026-04-06 09:45:00', 'Read'),
(3, 4, 'Your Hot Towel Shave with Marcus Johnson on Apr 7 at 10:00 AM has been confirmed.', 'Booking Confirmation', '2026-04-06 10:00:00', 'Read'),
(5, 5, 'Your Hair & Beard Combo with James Smith on Apr 8 at 11:00 AM has been confirmed.', 'Booking Confirmation', '2026-04-07 17:30:00', 'Read'),
(6, 6, 'Your Classic Haircut with James Smith on Apr 10 at 9:00 AM has been cancelled.', 'Cancellation', '2026-04-09 11:00:00', 'Read'),
(3, 7, 'Your Skin Fade with James Smith on Apr 13 at 10:00 AM has been confirmed.', 'Booking Confirmation', '2026-04-11 12:00:00', 'Unread'),
(5, 8, 'Your Hot Towel Shave with Marcus Johnson on Apr 14 at 11:00 AM has been confirmed.', 'Booking Confirmation', '2026-04-11 13:15:00', 'Unread');
