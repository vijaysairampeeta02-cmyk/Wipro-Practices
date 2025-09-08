function Logger(constructor: Functiom){
             console.log(`creating instance of: ${constructor.name}`;)

}

@Logger
class User{
    constructor(public name: string) {}
}

console.log(logger)