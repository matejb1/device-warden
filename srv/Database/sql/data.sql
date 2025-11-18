INSERT INTO device_type (name) VALUES 
('PC'),
('IP Camera'),
('NVR'),
('IOT'),
('NAS'),
('PLC'),
('Docker container'),
('VM');


INSERT INTO remote_protocol (name, port) VALUES
('RDP', 3389),
('VNC', 5900),
('SSH', 22);


INSERT INTO application_type (name) VALUES
('Desktop'),
('Database'),
('Web'),
('Mobile');

INSERT INTO os (name) VALUES
('Windows'),
('Linux'),
('MacOS'),
('Android'),
('iOS'),
('Other');
