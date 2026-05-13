#include <stdio.h>
#include <stdlib.h>
#include <math.h>

struct Circle{
  float diameter;
};

 struct Rectangle{
  float height;
  float width;
};

struct Cube{
  float height;
  float width;
  float depth;
} ;

struct Shape{
  int id;
  int type;
  union {
   struct Circle circle;
   struct Rectangle rectangle;
   struct Cube cube;
  } data;
};


struct Shape shapes[100];
int shapeCount = 0;
float Acircle=0,Arec=0,Acube=0;
int totalCircle=0,totalrec=0,totalCube=0;



void addCircle() {
      printf("write the diameter: ");
      scanf("%f", &shapes[shapeCount].data.circle.diameter);
      shapes[shapeCount].id = shapeCount + 1;
      shapes[shapeCount].type = 1; 
      shapeCount++;
      Acircle+=3.1416*shapes[shapeCount].data.circle.diameter*shapes[shapeCount].data.circle.diameter/4;
  totalCircle++;
    }
  
  void addRectangle() {
      printf("What is the height: ");
      scanf("%f", &shapes[shapeCount].data.rectangle.height);
      printf("What is the width: ");
      scanf("%f", &shapes[shapeCount].data.rectangle.width);
      shapes[shapeCount].id = shapeCount + 1;
      shapes[shapeCount].type = 2; // Rectangle
      shapeCount++;
      Arec+=shapes[shapeCount].data.rectangle.height*shapes[shapeCount].data.rectangle.width;
      totalrec++;
    } 
  
  void addCube() {
      printf("What is the height: ");
      scanf("%f", &shapes[shapeCount].data.cube.height);
      printf("What is the width: ");
      scanf("%f", &shapes[shapeCount].data.cube.width);
      printf("What is the depth: ");
      scanf("%f", &shapes[shapeCount].data.cube.depth);
      shapes[shapeCount].id = shapeCount + 1;
      shapes[shapeCount].type = 3; // Cube
      shapeCount++;
      float a=shapes[shapeCount].data.cube.height;
      float b=shapes[shapeCount].data.cube.width;
      float c=shapes[shapeCount].data.cube.depth;
      Acube+=2*((a*b)+(b*c)+(a*c));
      totalCube++;
    } 
  
    void listItems(){
        printf("Your list is: \n");
        for(int i=1; i<shapeCount; i++){
          printf("%d\t",shapes[i].id);
          if(shapes[i].type==1){
          printf("Circle   \t");
          printf("%.2f\n",shapes[i].data.circle.diameter);}
          else if(shapes[i].type==2){ 
          printf("rectangle\t");
          printf("%.2fx%.2f\n",shapes[shapeCount].data.rectangle.height,shapes[shapeCount].data.rectangle.width);}
          else{
          printf("Cube     \t");
          printf("%.2fx%.2fx%.2f\n",shapes[shapeCount].data.cube.height,shapes[shapeCount].data.cube.width,shapes[shapeCount].data.cube.width);}
        }
      }

      
void getStatistics(){
    float totalarea=totalCircle+totalCube+totalrec;
    printf("\nTotal shapes: %d\n", shapeCount);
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
  

int main() {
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
