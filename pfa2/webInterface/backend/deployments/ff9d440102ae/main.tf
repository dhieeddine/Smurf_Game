```terraform
resource "aws_vpc" "main" {
  cidr_block = "10.0.0.0/16"
  tags = {
    Name = "main-vpc"
  }
}

resource "aws_internet_gateway" "gw" {
  vpc_id = aws_vpc.main.id
  tags = {
    Name = "main-igw"
  }
}

resource "aws_route_table" "rt" {
  vpc_id = aws_vpc.main.id
  tags = {
    Name = "main-rt"
  }
}

resource "aws_route" "rt_to_igw" {
  route_table_id = aws_route_table.rt.id
  destination_cidr_block = "0.0.0.0/0"
  gateway_id = aws_internet_gateway.gw.id
}

resource "aws_subnet" "subnet1" {
  vpc_id = aws_vpc.main.id
  cidr_block = "10.0.1.0/24"
  availability_zone = "us-east-1a"
  tags = {
    Name = "subnet1"
  }
}

resource "aws_subnet" "subnet2" {
  vpc_id = aws_vpc.main.id
  cidr_block = "10.0.2.0/24"
  availability_zone = "us-east-1b"
  tags = {
    Name = "subnet2"
  }
}

resource "aws_instance" "pc1" {
  ami = "ami-0c55b9433839999a0"
  instance_type = "t3.micro"
  subnet_id = aws_subnet.subnet1.id
  tags = {
    Name = "pc1"
  }
}

resource "aws_instance" "pc2" {
  ami = "ami-0c55b9433839999a0"
  instance_type = "t3.micro"
  subnet_id = aws_subnet.subnet2.id
  tags = {
    Name = "pc2"
  }
}

resource "aws_network_interface" "switch1" {
  subnet_id = aws_subnet.subnet1.id
  private_ip = "10.0.1.1"
  security_groups = [aws_security_group.switch_sg.id]
  tags = {
    Name = "switch1"
  }
}

resource "aws_network_interface" "switch2" {
  subnet_id = aws_subnet.subnet2.id
  private_ip = "10.0.2.1"
  security_groups = [aws_security_group.switch_sg.id]
  tags = {
    Name = "switch2"
  }
}

resource "aws_security_group" "switch_sg" {
  name        = "switch-sg"
  description = "Security group for switches"
  vpc_id      = aws_vpc.main.id
  tags = {
    Name = "switch-sg"
  }
}
```