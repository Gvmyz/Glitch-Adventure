PROJECT=gameserver

build:
	docker image rm -f ${PROJECT}
	docker build -t ${PROJECT} .

start:
	docker run -d --name ${PROJECT} -p 8080:8080/udp ${PROJECT}

stop:
	docker kill ${PROJECT} 