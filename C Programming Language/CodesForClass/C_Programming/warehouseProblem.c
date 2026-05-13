#include<stdio.h>
//program using structures
struct shape{
  int id;
  int type;
  float diameter;
  float height;
  float width;
  float depth;
};

int totalShapes=1,totalCircle=0,totalrec=0,totalCube=0;
struct shape Sarray[101];
float Acircle=0,Arec=0,Acube=0;


void addCircle(){
  float n;
  printf("Add a circle? write Diameter= ");
  scanf("%f",&n);
  Sarray[totalShapes].diameter=n;
  Sarray[totalShapes].id=totalShapes;
  Sarray[totalShapes].type=1;
  totalShapes++;
  Acircle+=3.1416*n*n/4;
  totalCircle++;
}

void addRectangle(){
  printf("Add a rectangle? write height and width= ");
  scanf("%f%f",&Sarray[totalShapes].height,&Sarray[totalShapes].width);
  Sarray[totalShapes].id=totalShapes;
  Sarray[totalShapes].type=2;
  totalShapes++;
  Arec+=Sarray[totalShapes].height*Sarray[totalShapes].width;
  totalrec++;
}

void addCube(){
  printf("Add a Cube? write height and width and depth= ");
  scanf("%f%f%f",&Sarray[totalShapes].height,&Sarray[totalShapes].width,&Sarray[totalShapes]);
  Sarray[totalShapes].id=totalShapes;
  Sarray[totalShapes].type=3;
  totalShapes++;
  float a=Sarray[totalShapes].height;
  float b=Sarray[totalShapes].width;
  float c=Sarray[totalShapes].depth;
  Acube+=2*((a*b)+(b*c)+(a*c));
  totalCube++;
}

void listItems(){
  printf("Your list is: \n");
  for(int i=1; i<totalShapes; i++){
    printf("%d\t",Sarray[i].id);
    if(Sarray[i].type==1){
    printf("Circle   \t");
    printf("%.2f\n",Sarray[i].diameter);}
    else if(Sarray[i].type==2){ 
    printf("rectangle\t");
    printf("%.2fx%.2f\n",Sarray[i].height,Sarray[i].width);}
    else{
    printf("Cube     \t");
    printf("%.2fx%.2fx%.2f\n",Sarray[i].height,Sarray[i].width,Sarray[i].depth);}
  }
}

void getStatistics(){
  float totalarea=totalCircle+totalCube+totalrec;
  printf("\nTotal shapes: %d\n", totalShapes-1);
  printf("Total number of Rectangles: %d\n", totalrec);
  printf("Total number of Circles: %d\n", totalCircle);
  printf("Total number of Cubes: %d\n", totalCube);
  printf("Total area: %.2f\n", totalarea);

  float fraction=100/totalarea;
  printf("In percent: \n");
  printf("The total area occupied by rectangles:%f\n",fraction*totalrec);
  printf("The total area occupied by circles:%f\n",fraction*totalCircle);
  printf("The total area occupied by rectangles:%f\n",fraction*totalCube);

}


int main(){
    int onClick;
    do {
        printf("\n Your choice: \n");
        printf("1.Add a Circle\n");
        printf("2.add a Rectangle\n");
        printf("3.add a Cube\n");
        printf("4.List Items\n");
        printf("5.get Statistics\n");
        printf("6. Exit\n");
        printf("which one? : ");
        scanf("%d", &onClick);
    
        switch (onClick) {
        case 1:
          addCircle();
          break;
        case 2:
          addRectangle();
          break;
        case 3:
          addCube();
          break;
        case 4:
          listItems();
          break;
        case 5:
          getStatistics();
          break;
        case 6:
          printf("Exiting program.\n");
          return 0;
          break;
        }
      } while (onClick != 6);
    
      return 0;
    }


